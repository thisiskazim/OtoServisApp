"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { SelectField } from "@/components/forms/select-field";
import { setApiFormErrors } from "@/components/forms/set-api-form-errors";
import { TextField } from "@/components/forms/text-field";
import { TextareaField } from "@/components/forms/textarea-field";
import { FieldLegend } from "@/components/ui/field";
import { Button } from "@/components/ui/button";
import { createCustomer, type CreateCustomerInput } from "./customer-api";

export function CustomerForm() {
  const [saved, setSaved] = useState(false);
  const {
    register, handleSubmit, reset, setError, watch,
    formState: { errors, isSubmitting },
  } = useForm<CreateCustomerInput>({
    shouldUnregister: true,
    defaultValues: { customerType: "Individual", fullName: "", phone: "" },
  });
  const isCorporate = watch("customerType") === "Corporate";

  async function onSubmit(input: CreateCustomerInput) {
    setSaved(false);
    try {
      await createCustomer(input);
      reset();
      setSaved(true);
    } catch (error) {
      setApiFormErrors<CreateCustomerInput>(
        error,
        ["customerType", "fullName", "phone", "secondaryPhone", "email", "taxOffice", "taxNumber", "address", "notes"],
        setError,
        "Müşteri kaydedilemedi.",
      );
    }
  }

  return (
    <form noValidate onSubmit={handleSubmit(onSubmit)} onChange={() => setSaved(false)} className="grid gap-6">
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
        <p role="status" className="text-sm font-medium text-primary">{saved && "Müşteri kaydedildi."}</p>
        <Button type="submit" disabled={isSubmitting} aria-busy={isSubmitting}>
          {isSubmitting ? "Kaydediliyor…" : "Müşteriyi kaydet"}
        </Button>
      </div>
    </form>
  );
}
