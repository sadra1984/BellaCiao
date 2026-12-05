#!/usr/bin/env python3
"""Generate a local Bitcoin payment QR for the BellaCiao GitHub README.

The script asks for the public Bitcoin mainnet address locally. It does not
send the address to any website or network service.
"""

from pathlib import Path
import sys

BECH32_CHARSET = set("qpzry9x8gf2tvdw0s3jn54khce6mua7l")


def main() -> int:
    try:
        import qrcode
        from qrcode.constants import ERROR_CORRECT_M
    except ImportError:
        print('Missing dependency. Install it with: python -m pip install "qrcode[pil]"')
        return 1

    address = input("Paste your PUBLIC Bitcoin mainnet address (bc1...): ").strip()
    if address.startswith("bitcoin:"):
        print("Enter only the address, without the 'bitcoin:' prefix.")
        return 1

    normalized = address.lower()
    if not normalized.startswith("bc1"):
        print("This does not look like a Bitcoin mainnet Bech32 address (expected bc1...).")
        return 1
    if not (14 <= len(normalized) <= 90):
        print("The address length is outside the expected Bech32 range.")
        return 1
    if any(ch not in BECH32_CHARSET for ch in normalized[3:]):
        print("The address contains characters not used in a Bech32 address.")
        return 1
    if address.lower() != address and address.upper() != address:
        print("A Bech32 address must not mix uppercase and lowercase letters.")
        return 1

    # BIP 21 payment URI, without a fixed amount.
    payment_uri = f"bitcoin:{normalized}"

    qr = qrcode.QRCode(
        version=None,
        error_correction=ERROR_CORRECT_M,
        box_size=10,
        border=4,
    )
    qr.add_data(payment_uri)
    qr.make(fit=True)
    image = qr.make_image(fill_color="black", back_color="white")

    output_path = Path("assets") / "support" / "bitcoin-qr.png"
    output_path.parent.mkdir(parents=True, exist_ok=True)
    image.save(output_path)

    print(f"QR code saved to: {output_path.as_posix()}")
    print("The QR contains a Bitcoin payment URI with no preset amount.")
    print("No address was uploaded or sent anywhere by this script.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
