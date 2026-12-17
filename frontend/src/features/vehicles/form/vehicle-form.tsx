"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useRef, useState } from "react";
import { useForm } from "react-hook-form";
import { ChevronDown } from "lucide-react";
import { Button } from "@/components/ui/button";
import { TextField } from "@/components/forms/text-field";
import { TextareaField } from "@/components/forms/textarea-field";
import { setApiFormErrors } from "@/components/forms/set-api-form-errors";
import { readApiProblem } from "@/lib/api/problem";
import { CustomerPicker, type CustomerOption } from "./customer-picker";
import { QrTagLookup, type QrTagLookupState } from "./qr-tag-lookup";
import {
  listVehicles,
  type QrLookup,
  saveVehicle,
  vinPattern,
  type Vehicle,
  type VehicleInput,
} from "../api/vehicle-api";

const vehicleFields = [
  "customerId", "plateNumber", "brand", "model", "vin", "engineNumber",
  "modelYear", "fuelType", "transmissionType", "currentKm", "notes", "qrTagId",
] as const;

const additionalFields = ["notes", "engineNumber", "transmissionType", "fuelType"] as const;
const optionalText = (value: string | null) => value?.trim() || null;
const optionalNumber = (value: string | number | null | undefined) => value == null || value === "" ? null : Number(value);

export function VehicleForm({ vehicle, initialCustomer }: { vehicle?: Vehicle; initialCustomer?: CustomerOption }) {
  const router = useRouter();
  const [customer, setCustomer] = useState<CustomerOption | null>(initialCustomer ?? null);
  const [duplicateId, setDuplicateId] = useState("");
  const details = useRef<HTMLDetailsElement>(null);
  const { register, handleSubmit, setError, setValue, clearErrors, formState: { errors, isSubmitting } } = useForm<VehicleInput>({
    defaultValues: {
      customerId: vehicle?.customerId ?? "", plateNumber: vehicle?.plateNumber ?? "",
      brand: vehicle?.brand ?? "", model: vehicle?.model ?? "", vin: vehicle?.vin ?? "",
      engineNumber: vehicle?.engineNumber ?? "", modelYear: vehicle?.modelYear ?? null,
      fuelType: vehicle?.fuelType ?? "", transmissionType: vehicle?.transmissionType ?? "",
      currentKm: vehicle?.currentKm ?? null, notes: vehicle?.notes ?? "",
    },
  });
  const [qr, setQr] = useState<QrTagLookupState>({
    input: "",
    result: { kind: "idle" },
  });

  const qrTagId = qr.result.kind === "selected" ? qr.result.tagId : undefined;
  const mustCheckQr = Boolean(qr.input.trim()) && !qrTagId;

  function fillDetailsFromQr(details: QrLookup) {
    if (!vehicle) {
      if (details.brand) setValue("brand", details.brand, { shouldDirty: true });
      if (details.model) setValue("model", details.model, { shouldDirty: true });
      if (details.modelYear != null) {
        setValue("modelYear", details.modelYear, { shouldDirty: true });
      }
    }

    if (details.vin) setValue("vin", details.vin, { shouldDirty: true });
  }

  async function submit(values: VehicleInput) {
    if (mustCheckQr) return;
    clearErrors();
    setDuplicateId("");
    const payload: VehicleInput = {
      ...values,
      qrTagId,
      plateNumber: values.plateNumber.replace(/\s+/g, "").toUpperCase(),
      brand: values.brand.trim(),
      model: values.model.trim(),
      vin: optionalText(values.vin)?.toUpperCase() ?? null,
      engineNumber: optionalText(values.engineNumber),
      fuelType: optionalText(values.fuelType),
      transmissionType: optionalText(values.transmissionType),
      notes: optionalText(values.notes),
    };
    try {
      await saveVehicle(payload, vehicle?.id);
      router.replace(vehicle ? "/araclar?durum=guncellendi" : "/araclar?durum=eklendi");
    } catch (error) {
      const fieldErrors = readApiProblem(error).errors;
      if (details.current && additionalFields.some(field => fieldErrors?.[field])) {
        details.current.open = true;
      }

      setApiFormErrors(error, vehicleFields, setError, "Araç kaydedilemedi.");

      if (!vehicle && payload.vin && fieldErrors?.vin && vinPattern.test(payload.vin)) {
        try {
          const match = await listVehicles(1, 1, payload.vin);
          setDuplicateId(match.items[0]?.id ?? "");
        } catch {
          // Arama başarısız olsa da şasi alanındaki kayıt hatası görünür.
        }
      }
    }
  }

  return <form noValidate onSubmit={handleSubmit(submit)} onChange={() => setDuplicateId("")} className="grid gap-6">
    <fieldset disabled={isSubmitting} className="grid min-w-0 gap-5">
      <QrTagLookup
        state={qr}
        vehicle={vehicle}
        saveError={errors.qrTagId?.message}
        onChange={next => {
          setQr(next);
          clearErrors("qrTagId");
        }}
        onDetails={fillDetailsFromQr}
      />
      <input type="hidden" {...register("customerId", { required: "Bir müşteri seçin." })} />
      <CustomerPicker selected={customer} error={errors.customerId?.message} onSelect={c => {
        setCustomer(c); setValue("customerId", c.id, { shouldValidate: true, shouldDirty: true });
      }} />
      <div className="grid gap-4 border-t pt-5 sm:grid-cols-2">
        <TextField id="plateNumber" label="Plaka" required placeholder="34 ABC 123" className="uppercase"
          error={errors.plateNumber?.message} {...register("plateNumber", { validate: value => {
            const plate = value.replace(/\s+/g, "");
            if (!plate) return "Plakayı girin.";
            return plate.length <= 13 || "Plaka boşluklar hariç en fazla 13 karakter olabilir.";
          } })} />
        <TextField id="vin" label="Şasi numarası (isteğe bağlı)" placeholder="17 karakter" maxLength={17} className="uppercase" autoCapitalize="characters" spellCheck={false}
          error={errors.vin?.message} {...register("vin", { validate: value => !value?.trim() || vinPattern.test(value.trim()) || "17 karakter girin. I, O ve Q kullanılamaz." })} />
        <TextField id="brand" label="Marka" required maxLength={100} error={errors.brand?.message}
          {...register("brand", { validate: v => Boolean(v.trim()) || "Markayı girin." })} />
        <TextField id="model" label="Model" required maxLength={100} error={errors.model?.message}
          {...register("model", { validate: v => Boolean(v.trim()) || "Modeli girin." })} />
        <TextField id="modelYear" label="Model yılı" type="number" inputMode="numeric" error={errors.modelYear?.message}
          {...register("modelYear", { setValueAs: optionalNumber, validate: n => n == null || (Number.isInteger(n) && n >= 1000 && n <= 9999) || "Dört haneli model yılı girin." })} />
        <TextField id="currentKm" label="Kilometre" type="number" min={0} inputMode="numeric" error={errors.currentKm?.message}
          {...register("currentKm", { setValueAs: optionalNumber, validate: n => n == null || (Number.isInteger(n) && n >= 0 && n <= 2000000) || "Geçerli bir kilometre girin." })} />
      </div>
      <details ref={details} className="group rounded-lg border">
        <summary className="flex min-h-11 cursor-pointer list-none items-center justify-between px-4 py-3 text-sm font-medium">Diğer araç bilgileri<ChevronDown className="size-4 transition-transform group-open:rotate-180" /></summary>
        <div className="grid gap-4 border-t p-4 sm:grid-cols-2">
          <TextField id="fuelType" label="Yakıt türü" error={errors.fuelType?.message} {...register("fuelType")} />
          <TextField id="transmissionType" label="Şanzıman" error={errors.transmissionType?.message} {...register("transmissionType")} />
          <TextField id="engineNumber" label="Motor numarası" error={errors.engineNumber?.message} {...register("engineNumber")} />
          <div className="sm:col-span-2"><TextareaField id="notes" label="Servis notu" rows={3} error={errors.notes?.message} {...register("notes")} /></div>
        </div>
      </details>
    </fieldset>
    {errors.root?.message && <p role="alert" className="text-sm text-destructive">{errors.root.message}</p>}
    {duplicateId && <Link className="text-sm font-medium text-primary underline" href={`/araclar/${duplicateId}/duzenle`}>Bu şasiye kayıtlı aracı aç</Link>}
    <div className="flex flex-wrap items-center justify-end gap-2 border-t pt-4">
      <Button asChild variant="outline" className="h-11"><Link href="/araclar">Vazgeç</Link></Button>
      <Button
        className="h-11"
        type="submit"
        disabled={isSubmitting || mustCheckQr}
      >
        {isSubmitting
          ? "Kaydediliyor…"
          : vehicle
            ? "Değişiklikleri kaydet"
            : "Aracı kaydet"}
      </Button>
    </div>
  </form>;
}
