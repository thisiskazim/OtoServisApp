"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { SelectField } from "@/components/forms/select-field";
import { setApiFormErrors } from "@/components/forms/set-api-form-errors";
import { TextField } from "@/components/forms/text-field";
import { TextareaField } from "@/components/forms/textarea-field";
import { FieldLegend } from "@/components/ui/field";
import { Button } from "@/components/ui/button";
import Link from "next/link";
import { createCustomer, updateCustomer, type CustomerInput, type CustomerDetails } from "./customer-api";


type CustomerFormProps = {
  customer?: CustomerDetails;
};

export function CustomerForm({ customer }: CustomerFormProps) {
  const [savedId, setSavedId] = useState<string | null>(null);

  const {
    register, handleSubmit, reset, setError, watch,
    formState: { errors, isSubmitting },
  } = useForm<CustomerInput>({
    shouldUnregister: true,
    defaultValues: {
      customerType: customer?.customerType ?? "Individual",
      fullName: customer?.fullName ?? "",
      phone: customer?.phone ?? "",
      secondaryPhone: customer?.secondaryPhone ?? "",
      email: customer?.email ?? "",
      address: customer?.address ?? "",
      taxOffice: customer?.taxOffice ?? "",
      taxNumber: customer?.taxNumber ?? "",
      notes: customer?.notes ?? "",
    },
  });


  const isCorporate = watch("customerType") === "Corporate";


  async function onSubmit(input: CustomerInput) {
    setSavedId(null);

    try {
      if (customer) {
        await updateCustomer(customer.id, input);
        reset(input);
        setSavedId(customer.id);
      } else {
        const id = await createCustomer(input);
        reset();
        setSavedId(id);
      }
    } catch (error) {
      setApiFormErrors<CustomerInput>(
        error,
        [
          "customerType", "fullName", "phone", "secondaryPhone", "email",
          "taxOffice", "taxNumber", "address", "notes",
        ],
        setError,
        "Müşteri bilgileri kaydedilemedi.",
      );
    }
  }


  return (
    <form noValidate onSubmit={handleSubmit(onSubmit)} onChange={() => setSavedId(null)} className="grid gap-6">
      <fieldset disabled={isSubmitting} aria-label="Müşteri bilgileri" className="grid gap-5 sm:grid-cols-2">
        <div className="sm:col-span-2 sm:max-w-xs">
          <SelectField id="customerType" label="Müşteri türü" error={errors.customerType?.message}
            {...register("customerType")}>
            <option value="Individual">Bireysel</option>
            <option value="Corporate">Kurumsal</option>
          </SelectField>
        </div>
        <TextField id="fullName" label={isCorporate ? "Firma adı" : "Ad soyad"}
          autoComplete={isCorporate ? "organization" : "name"} maxLength={200} required
          error={errors.fullName?.message}
          {...register("fullName", { validate: value => Boolean(value.trim()) || "Müşteri adını girin." })} />
        <TextField id="phone" label="Telefon" type="tel" inputMode="numeric" autoComplete="tel-national"
          placeholder="05321234567" required error={errors.phone?.message}
          {...register("phone", {
            required: "Telefon numarasını girin.",
            pattern: { value: /^0[0-9]{10}$/, message: "Telefon numarası 0 ile başlamalı ve 11 rakamdan oluşmalıdır." },
          })} />
      </fieldset>
      <fieldset disabled={isSubmitting} className="grid gap-5 border-t pt-4 sm:grid-cols-2">
        <FieldLegend>İsteğe bağlı bilgiler</FieldLegend>
        <TextField
          id="secondaryPhone"
          label="İkinci telefon"
          type="tel"
          maxLength={30}
          error={errors.secondaryPhone?.message}
          {...register("secondaryPhone")}
        />
        <TextField
          id="email"
          label="E-posta"
          type="email"
          autoComplete="email"
          error={errors.email?.message}
          {...register("email")}
        />
        {isCorporate && (
          <>
            <TextField
              id="taxOffice"
              label="Vergi dairesi"
              error={errors.taxOffice?.message}
              {...register("taxOffice")}
            />
            <TextField
              id="taxNumber"
              label="Vergi numarası"
              type="text"
              inputMode="numeric"
              error={errors.taxNumber?.message}
              {...register("taxNumber")}
            />
          </>
        )}
        <TextareaField
          id="address"
          label="Adres"
          autoComplete="street-address"
          rows={3}
          error={errors.address?.message}
          {...register("address")}
        />
        <TextareaField
          id="notes"
          label="Notlar"
          rows={3}
          error={errors.notes?.message}
          {...register("notes")}
        />
      </fieldset>
      {errors.root?.message && <p role="alert" className="text-sm text-destructive">{errors.root.message}</p>}

      <div className="flex flex-wrap items-center justify-between gap-3 border-t pt-5">
        <div role="status" className="text-sm text-primary">
          {savedId && (customer ? "Müşteri güncellendi." : "Müşteri kaydedildi.")}
          {savedId && !customer && (
            <Link href={`/musteriler/${savedId}/duzenle`} className="ml-2 underline">
              Müşteriyi düzenle
            </Link>
          )}
        </div>

        <Button type="submit" disabled={isSubmitting} aria-busy={isSubmitting}>
          {isSubmitting ? "Kaydediliyor…" : customer ? "Değişiklikleri kaydet" : "Müşteriyi kaydet"}
        </Button>
      </div>

    </form>
  );
}
