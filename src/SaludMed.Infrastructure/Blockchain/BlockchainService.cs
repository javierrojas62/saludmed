using Microsoft.EntityFrameworkCore;
using SaludMed.Domain.Entities;
using SaludMed.Domain.Interfaces;
using SaludMed.Infrastructure.Data;

namespace SaludMed.Infrastructure.Blockchain;

public class BlockchainService : IBlockchainService
{
    private readonly AppDbContext _db;

    public BlockchainService(AppDbContext db)
    {
        _db = db;
    }

    public Block CreateGenesisBlock()
    {
        return new Block
        {
            Index = 0,
            Timestamp = DateTime.UtcNow,
            DataHash = "GenesisBlock-SaludMed",
            PreviousHash = "0",
            Nonce = 0
        };
    }

    public async Task<Block> AddBlockAsync(int patientRecordId, string dataHash)
    {
        var lastBlock = await GetLastBlockAsync();
        var previousHash = lastBlock?.Hash ?? "0";
        var newIndex = (lastBlock?.Index ?? -1) + 1;

        var block = new Block
        {
            Index = newIndex,
            Timestamp = DateTime.UtcNow,
            DataHash = dataHash,
            PreviousHash = previousHash,
            PatientRecordId = patientRecordId,
            Nonce = 0
        };

        block.MineBlock(difficulty: 2);
        _db.Blocks.Add(block);
        await _db.SaveChangesAsync();
        return block;
    }

    public async Task<bool> VerifyChainAsync()
    {
        var blocks = await _db.Blocks.OrderBy(b => b.Index).ToListAsync();
        if (blocks.Count == 0) return true;

        for (int i = 0; i < blocks.Count; i++)
        {
            var block = blocks[i];
            var computedHash = block.CalculateHash();
            if (computedHash != block.Hash)
                return false;

            if (i > 0 && block.PreviousHash != blocks[i - 1].Hash)
                return false;
        }
        return true;
    }

    public async Task<List<Block>> GetChainAsync()
    {
        return await _db.Blocks.OrderBy(b => b.Index).ToListAsync();
    }

    public async Task<Block?> GetLastBlockAsync()
    {
        return await _db.Blocks.OrderByDescending(b => b.Index).FirstOrDefaultAsync();
    }
}
