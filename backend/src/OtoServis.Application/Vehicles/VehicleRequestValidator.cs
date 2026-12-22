using OtoServis.Application.Customers;
using OtoServis.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OtoServis.Application.Vehicles
{

    public static class VehicleRequestValidator
    {
        public static Dictionary<string, string[]> Validate(VehicleRequest request, bool requireVersion = false)
        {
            var errors = new Dictionary<string, string[]>();

            if (requireVersion && (request.Version is null || request.Version == Guid.Empty))
                errors["version"] = ["Güncel araç kaydını açıp tekrar deneyin."];

            if (request.CustomerId == Guid.Empty)
                errors["customerId"] = ["Bir müşteri seçmelisiniz."];

            if (string.IsNullOrWhiteSpace(request.PlateNumber))
            {
                errors["plateNumber"] = ["Plaka zorunludur."];
            }
            else
            {
                try
                {
                    Vehicle.NormalizePlateNumber(request.PlateNumber);
                }
                catch (ArgumentException)
                {
                    errors["plateNumber"] =
                        [$"Plaka boşluklar hariç en fazla {Vehicle.PlateNumberMaxLength} karakter olabilir."];
                }
            }

            if (string.IsNullOrWhiteSpace(request.Brand))
                errors["brand"] = ["Marka zorunludur."];
            else if (request.Brand.Trim().Length > Vehicle.BrandMaxLength)
                errors["brand"] = [$"Marka en fazla {Vehicle.BrandMaxLength} karakter olabilir."];

            if (string.IsNullOrWhiteSpace(request.Model))
                errors["model"] = ["Model zorunludur."];
            else if (request.Model.Trim().Length > Vehicle.ModelMaxLength)
                errors["model"] = [$"Model en fazla {Vehicle.ModelMaxLength} karakter olabilir."];

            try
            {
                if (!string.IsNullOrWhiteSpace(request.Vin))
                    Vehicle.NormalizeVin(request.Vin);
            }
            catch (ArgumentException)
            {
                errors["vin"] =
                    ["Şasi numarası 17 harf veya rakamdan oluşmalı ve I, O, Q içermemelidir."];
            }

            if (request.CurrentKm is < 0)
                errors["currentKm"] = ["Kilometre negatif olamaz."];

            if (request.ModelYear is < 1000 or > 9999)
                errors["modelYear"] = ["Model yılı dört haneli olmalıdır."];

            return errors;
        }
    }

}
