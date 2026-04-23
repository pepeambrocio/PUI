using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using PUI.Application.Interfaces;

namespace PUI.Infrastructure.Services;

/// <summary>
/// Implementa cifrado AES-256-GCM para biométricos según sección 9 del manual.
/// El nonce (12 bytes) y el tag de autenticación (16 bytes) se anteponen al ciphertext
/// en el resultado base64: [nonce(12)][tag(16)][ciphertext].
/// </summary>
public class BiometricoService(IConfiguration configuration) : IBiometricoService
{
    private readonly byte[] _clave = ObtenerClave(configuration);

    private static byte[] ObtenerClave(IConfiguration config)
    {
        var claveB64 = config["Biometricos:ClaveAes256Base64"]
            ?? throw new InvalidOperationException("Biometricos:ClaveAes256Base64 no configurado.");
        var clave = Convert.FromBase64String(claveB64);
        if (clave.Length != 32)
            throw new InvalidOperationException("La clave AES-256 debe tener exactamente 32 bytes.");
        return clave;
    }

    public string CifrarBase64(byte[] datos)
    {
        var nonce = new byte[AesGcm.NonceByteSizes.MaxSize]; // 12 bytes
        RandomNumberGenerator.Fill(nonce);

        var ciphertext = new byte[datos.Length];
        var tag = new byte[AesGcm.TagByteSizes.MaxSize]; // 16 bytes

        using var aes = new AesGcm(_clave, AesGcm.TagByteSizes.MaxSize);
        aes.Encrypt(nonce, datos, ciphertext, tag);

        // Formato: nonce + tag + ciphertext
        var resultado = new byte[nonce.Length + tag.Length + ciphertext.Length];
        Buffer.BlockCopy(nonce, 0, resultado, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, resultado, nonce.Length, tag.Length);
        Buffer.BlockCopy(ciphertext, 0, resultado, nonce.Length + tag.Length, ciphertext.Length);

        return Convert.ToBase64String(resultado);
    }

    public byte[] DescifrarBase64(string datosBase64)
    {
        var datos = Convert.FromBase64String(datosBase64);

        var nonceLen = AesGcm.NonceByteSizes.MaxSize;   // 12
        var tagLen = AesGcm.TagByteSizes.MaxSize;        // 16

        var nonce = datos[..nonceLen];
        var tag = datos[nonceLen..(nonceLen + tagLen)];
        var ciphertext = datos[(nonceLen + tagLen)..];

        var plaintext = new byte[ciphertext.Length];

        using var aes = new AesGcm(_clave, AesGcm.TagByteSizes.MaxSize);
        aes.Decrypt(nonce, ciphertext, tag, plaintext);

        return plaintext;
    }
}
