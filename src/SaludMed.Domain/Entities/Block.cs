using System.Security.Cryptography;
using System.Text;

namespace SaludMed.Domain.Entities;

public class Block
{
    public int Id { get; set; }
    public int Index { get; set; }
    public DateTime Timestamp { get; set; }
    public string DataHash { get; set; } = string.Empty;
    public string PreviousHash { get; set; } = string.Empty;
    public string Hash { get; set; } = string.Empty;
    public int Nonce { get; set; }
    public int PatientRecordId { get; set; }
    public PatientRecord? PatientRecord { get; set; }

    public string CalculateHash()
    {
        var input = $"{Index}{Timestamp}{DataHash}{PreviousHash}{Nonce}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexStringLower(bytes);
    }

    public void MineBlock(int difficulty = 2)
    {
        var prefix = new string('0', difficulty);
        while (Hash.Length == 0 || Hash[..difficulty] != prefix)
        {
            Nonce++;
            Hash = CalculateHash();
        }
    }
}
