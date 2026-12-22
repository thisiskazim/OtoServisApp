using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Domain.Entities
{
    public sealed class Vehicle: TenantBaseEntity
    {
        public const int VinLength = 17;
        public const int PlateNumberMaxLength = 13;
        public const int BrandMaxLength = 100;
        public const int ModelMaxLength = 100;

        public Guid Version { get; private set; } = Guid.NewGuid();
        public Guid CustomerId { get; private set; }
        public string PlateNumber { get; private set; } = string.Empty;
        public string Brand { get; private set; } = string.Empty;
        public string Model { get; private set; } = string.Empty;

        public string? Vin { get; private set; }
        public string? EngineNumber { get; private set; }
        public int? ModelYear { get; private set; }
        public string? FuelType { get; private set; }
        public string? TransmissionType { get; private set; }
        public int? CurrentKm { get; private set; }
        public string? Notes { get; private set; }

        // EF Core için.
        private Vehicle()
        {
        }

        public Vehicle(
          Guid tenantId,
          Guid customerId,
          string plateNumber,
          string brand,
          string model,
          string? engineNumber = null,
          int? modelYear = null,
          string? fuelType = null,
          string? transmissionType = null,
          int? currentKm = null,
          string? notes = null,
          string? vin = null)
          : base(tenantId)
        {
            SetInformation(
                customerId, plateNumber, brand, model,
                engineNumber, modelYear, fuelType, transmissionType, currentKm, notes, vin);
        }

        public void UpdateInformation(
            Guid customerId,
            string plateNumber,
            string brand,
            string model,
            string? engineNumber,
            int? modelYear,
            string? fuelType,
            string? transmissionType,
            int? currentKm,
            string? notes,
            string? vin)
        {
            SetInformation(
                customerId, plateNumber, brand, model,
                engineNumber, modelYear, fuelType, transmissionType, currentKm, notes, vin);

            Version = Guid.NewGuid();
            MarkUpdated();
        }

        private void SetInformation(
            Guid customerId,
            string plateNumber,
            string brand,
            string model,
            string? engineNumber,
            int? modelYear,
            string? fuelType,   
            string? transmissionType,
            int? currentKm,
            string? notes,
            string? vin)
        {
            if (customerId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Araç bir müşteriye bağlı olmalıdır.", nameof(customerId));
            }

            if (currentKm is < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(currentKm), "Kilometre negatif olamaz.");
            }

            if (modelYear is < 1000 or > 9999)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(modelYear), "Model yılı dört haneli olmalıdır.");
            }

            var normalizedPlate = NormalizePlateNumber(plateNumber);
            var validatedBrand = RequiredText(brand, BrandMaxLength, nameof(brand), "Marka");
            var validatedModel = RequiredText(model, ModelMaxLength, nameof(model), "Model");
            var normalizedVin = string.IsNullOrWhiteSpace(vin) ? null : NormalizeVin(vin);

            Vin = normalizedVin;
            CustomerId = customerId;
            PlateNumber = normalizedPlate;
            Brand = validatedBrand;
            Model = validatedModel;
            EngineNumber = OptionalText(engineNumber);
            ModelYear = modelYear;
            FuelType = OptionalText(fuelType);
            TransmissionType = OptionalText(transmissionType);
            CurrentKm = currentKm;
            Notes = OptionalText(notes);
        }
        public static string NormalizeVin(string vin)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(vin);

            var value = vin.Trim();

            if (value.Length != VinLength || !value.All(char.IsAsciiLetterOrDigit))
            {
                throw new ArgumentException(
                    "Şasi numarası 17 harf veya rakamdan oluşmalıdır.",
                    nameof(vin));
            }

            var normalized = value.ToUpperInvariant();

            if (normalized.Any(c => c is 'I' or 'O' or 'Q'))
            {
                throw new ArgumentException(
                    "Şasi numarasında I, O veya Q harfi kullanılamaz.",
                    nameof(vin));
            }

            return normalized;
        }

        public static string NormalizePlateNumber(string plateNumber)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(plateNumber);

            var normalized = string.Concat(plateNumber.Where(c => !char.IsWhiteSpace(c)))
                .ToUpperInvariant();

            if (normalized.Length > PlateNumberMaxLength)
            {
                throw new ArgumentException(
                    $"Plaka en fazla {PlateNumberMaxLength} karakter olabilir.",
                    nameof(plateNumber));
            }

            return normalized;
        }

        private static string RequiredText(
            string value, int maxLength, string parameterName, string label)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);

            var trimmed = value.Trim();

            if (trimmed.Length > maxLength)
            {
                throw new ArgumentException(
                    $"{label} en fazla {maxLength} karakter olabilir.", parameterName);
            }

            return trimmed;
        }

        private static string? OptionalText(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
