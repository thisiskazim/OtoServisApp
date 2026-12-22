"use client";

import axios from "axios";
import Link from "next/link";
import { TextField } from "@/components/forms/text-field";
import { Button } from "@/components/ui/button";
import { lookupVehicleQr, type QrLookup } from "../api/vehicle-api";

type QrLookupResult =
  | { kind: "idle" }
  | { kind: "checking" }
  | { kind: "error"; message: string }
  | { kind: "existing"; vehicleId: string }
  | { kind: "selected"; tagId: string; alreadyLinked: boolean };

export type QrTagLookupState = {
  input: string;
  result: QrLookupResult;
};

type QrTagLookupProps = {
  state: QrTagLookupState;
  vehicleId?: string;
  getCurrentVin: () => string | null;
  saveError?: string;
  onChange: (state: QrTagLookupState) => void;
  onDetails: (details: QrLookup) => void;
};

const qrKeyPattern =
  /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;

export function editVehicleWithQrHref(vehicleId: string, qrKey?: string) {
  const path = `/araclar/${vehicleId}/duzenle`;
  return qrKey ? `${path}?qr=${encodeURIComponent(qrKey)}` : path;
}

export function QrTagLookup({
  state,
  vehicleId,
  getCurrentVin,
  saveError,
  onChange,
  onDetails,
}: QrTagLookupProps) {
  const { input, result } = state;
  const key = input.trim();
  const checking = result.kind === "checking";
  const fieldError = result.kind === "error" ? result.message : saveError;

  async function checkQr() {
    if (!key || checking) return;

    function showResult(result: QrLookupResult) {
      onChange({ input, result });
    }

    if (!qrKeyPattern.test(key)) {
      showResult({ kind: "error", message: "Geçerli bir QR anahtarı girin." });
      return;
    }

    showResult({ kind: "checking" });

    let qr: QrLookup;
    try {
      qr = await lookupVehicleQr(key);
    } catch (error) {
      const status = axios.isAxiosError(error) ? error.response?.status : undefined;
      showResult({
        kind: "error",
        message: status === 404
          ? "QR etiketi bulunamadı veya pasif."
          : "Etiket sorgulanamadı. API bağlantısını kontrol edin.",
      });
      return;
    }

    if (qr.conflictingVins) {
      showResult({
        kind: "error",
        message: "Etikette farklı şasi numaraları var. Araç ve etiketi kontrol edin.",
      });
      return;
    }

    if (qr.localVehicleId && qr.localVehicleId !== vehicleId) {
      showResult({ kind: "existing", vehicleId: qr.localVehicleId });
      return;
    }

    const alreadyLinked = Boolean(qr.isLinkedToLocalVehicle && qr.localVehicleId === vehicleId);
    const enteredVin = getCurrentVin()?.trim().toUpperCase();
    if (!alreadyLinked && enteredVin && qr.vin && enteredVin !== qr.vin) {
      showResult({ kind: "error", message: "Etiketteki şasi bu aracın şasisiyle uyuşmuyor." });
      return;
    }

    if (!alreadyLinked) onDetails(qr);
    showResult({ kind: "selected", tagId: qr.qrTagId, alreadyLinked });
  }

  return (
    <div className="grid gap-2 rounded-xl border bg-secondary/20 p-4">
      <div className="flex flex-wrap items-end gap-2">
        <div className="min-w-0 flex-auto">
          <TextField
            id="qr-key"
            label="QR anahtarı (isteğe bağlı)"
            placeholder="Etiketin anahtarını yapıştırın"
            value={input}
            disabled={checking}
            autoComplete="off"
            spellCheck={false}
            error={fieldError}
            onChange={event => onChange({
              input: event.target.value,
              result: { kind: "idle" },
            })}
            onKeyDown={event => {
              if (event.key === "Enter") {
                event.preventDefault();
                void checkQr();
              }
            }}
          />
        </div>
        <Button
          type="button"
          variant="outline"
          disabled={!key || checking}
          onClick={() => void checkQr()}
        >
          {checking ? "Sorgulanıyor…" : "Sorgula"}
        </Button>
      </div>

      {result.kind === "selected" && !saveError && (
        <p role="status" className="text-sm">
          {result.alreadyLinked ? "Etiket bu araca bağlı." : "Etiket seçildi. Kaydettiğinizde araca bağlanacak."}
        </p>
      )}

      {result.kind === "existing" && (
        <p role="status" className="text-sm">
          Bu araç servisinizde zaten kayıtlı.{" "}
          <Link
            href={editVehicleWithQrHref(result.vehicleId, key)}
            className="font-medium text-primary underline"
          >
            Mevcut aracı aç
          </Link>
        </p>
      )}
    </div>
  );
}
