using System.Security.Cryptography;
using System.Text;

namespace blockchain.Models
{
    public class Block
    {
        public int Id { get; set; } 
        public string Hash { get; set; } 
        public string PreviousHash { get; set; } 
        public DateTime Timestamp { get; set; } 
        public Transaction Transaction { get; set; }
        public int TransactionId { get; set; }
        public string GetConcatenatedString()
        {
            var sb = new StringBuilder();

            sb.AppendLine($"Блок #{Id}");
            sb.AppendLine($"Хэш предыдущего блока: {PreviousHash}");
            sb.AppendLine($"Временная метка: {Timestamp:yyyy-MM-dd HH:mm:ss}");

            if (Transaction != null)
            {
                sb.AppendLine($"Идентификатор продукта: {Transaction.ProductIdentifier}");
                sb.AppendLine($"Описание: {Transaction.Description}");
                sb.AppendLine($"Происхождение: {Transaction.Origin}");
                sb.AppendLine($"Вес: {Transaction.Weight}");
                sb.AppendLine($"Объем: {Transaction.Volume}");
                sb.AppendLine($"Параметры безопасности: {Transaction.SafetyParameters}");
                sb.AppendLine($"Статус: {Transaction.Status}");
                sb.AppendLine($"Детали передвижения: {Transaction.MovementDetails}");
                sb.AppendLine($"Документация: {Transaction.Documentation}");
                sb.AppendLine($"Способ доставки: {Transaction.DeliveryMethod}");
                sb.AppendLine($"Транспортная компания: {Transaction.TransportCompany}");
                sb.AppendLine($"Участники: {Transaction.Participants}");
            }

            return sb.ToString();
        }
        public string CalculateHash()
        {
            var data = GetConcatenatedString();

            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}
