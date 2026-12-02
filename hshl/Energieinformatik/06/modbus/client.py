"""Beispiel: Messwerte der Wetterstation zyklisch lesen und als CSV speichern.

Vollstaendiges, lauffaehiges Beispiel fuer die Lufttemperatur (Referenz 40011,
PDU-Adresse 10/11) und die relative Luftfeuchtigkeit (PDU-Adresse 12/13).
Alle weiteren Messwerte aus REGISTERPLAN.md zu lesen und zu interpretieren
ist Teil der Uebung.
"""

from __future__ import annotations

import csv
import struct
import time
from datetime import datetime

from pymodbus.client import ModbusTcpClient

ANZAHL_MESSUNGEN = 10
INTERVALL_S = 2
CSV_DATEI = "messwerte.csv"


def read_values(client):
	"""Liest die Messwerte und gibt sie als Dict zurueck."""
	try:
		antwort = client.read_holding_registers(address=10, count=2, device_id=1)
		low, high = antwort.registers
		raw = (high << 16) | low
		tair = struct.unpack(">f", struct.pack(">I", raw))[0]

		antwort = client.read_holding_registers(address=12, count=2, device_id=1)
		low, high = antwort.registers
		raw = (high << 16) | low
		rh = struct.unpack(">f", struct.pack(">I", raw))[0]

		return {
			"error" : false,
			"lufttemperatur_c": tair,
			"rel_luftfeuchte_pct": rh,
		}
	except:
		return { "error": true }


client = ModbusTcpClient("127.0.0.1", port=1502)
client.connect()


with open(CSV_DATEI, "w", newline="", encoding="utf-8") as f:
	writer = None

	for i in range(ANZAHL_MESSUNGEN):
		werte = read_values(client)
		if !werte["error"]: 
			zeile = {"zeitstempel": datetime.now().isoformat(timespec="seconds"), **werte}
			# Kopfzeile beim ersten Datensatz aus den Dict-Schluesseln erzeugen
			if writer is None:
				writer = csv.DictWriter(f, fieldnames=list(zeile.keys()))
				writer.writeheader()
			writer.writerow(zeile)
			f.flush()

			print(
				f"[{i + 1}/{ANZAHL_MESSUNGEN}] {zeile['zeitstempel']}  "
				f"Lufttemperatur: {werte['lufttemperatur_c']:.1f} °C  "
				f"Rel. Luftfeuchtigkeit: {werte['rel_luftfeuchte_pct']:.1f} %"
			)

			if i < ANZAHL_MESSUNGEN - 1:
				time.sleep(INTERVALL_S)
		else:
			print("Fehler beim lesen!")

	client.close()

print(f"Messwerte gespeichert in {CSV_DATEI}")
