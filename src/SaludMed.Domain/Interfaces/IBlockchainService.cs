using SaludMed.Domain.Entities;

namespace SaludMed.Domain.Interfaces;

public interface IBlockchainService
{
    Task<Block> AddBlockAsync(int patientRecordId, string dataHash);
    Task<bool> VerifyChainAsync();
    Task<List<Block>> GetChainAsync();
    Task<Block?> GetLastBlockAsync();
    Block CreateGenesisBlock();
}
