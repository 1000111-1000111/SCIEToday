// Decompiled with JetBrains decompiler
// Type: SCIEToday.StringCipher
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

#nullable disable
namespace SCIEToday
{
  public static class StringCipher
  {
    private const int Keysize = 128;
    private const int DerivationIterations = 1000;

    public static string Encrypt(string plainText, string passPhrase)
    {
      try
      {
        byte[] numArray1 = StringCipher.Generate128BitsOfRandomEntropy();
        byte[] numArray2 = StringCipher.Generate128BitsOfRandomEntropy();
        byte[] bytes1 = Encoding.UTF8.GetBytes(plainText);
        using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(passPhrase, numArray1, 1000))
        {
          byte[] bytes2 = rfc2898DeriveBytes.GetBytes(16);
          using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
          {
            rijndaelManaged.BlockSize = 128;
            rijndaelManaged.Mode = CipherMode.CBC;
            rijndaelManaged.Padding = PaddingMode.PKCS7;
            using (ICryptoTransform encryptor = rijndaelManaged.CreateEncryptor(bytes2, numArray2))
            {
              using (MemoryStream memoryStream = new MemoryStream())
              {
                using (CryptoStream cryptoStream = new CryptoStream((Stream) memoryStream, encryptor, CryptoStreamMode.Write))
                {
                  cryptoStream.Write(bytes1, 0, bytes1.Length);
                  cryptoStream.FlushFinalBlock();
                  byte[] array = ((IEnumerable<byte>) ((IEnumerable<byte>) numArray1).Concat<byte>((IEnumerable<byte>) numArray2).ToArray<byte>()).Concat<byte>((IEnumerable<byte>) memoryStream.ToArray()).ToArray<byte>();
                  memoryStream.Close();
                  cryptoStream.Close();
                  return Convert.ToBase64String(array);
                }
              }
            }
          }
        }
      }
      catch (Exception ex)
      {
        return "";
      }
    }

    public static string Decrypt(string cipherText, string passPhrase)
    {
      try
      {
        byte[] source = Convert.FromBase64String(cipherText);
        byte[] array1 = ((IEnumerable<byte>) source).Take<byte>(16).ToArray<byte>();
        byte[] array2 = ((IEnumerable<byte>) source).Skip<byte>(16).Take<byte>(16).ToArray<byte>();
        byte[] array3 = ((IEnumerable<byte>) source).Skip<byte>(32).Take<byte>(source.Length - 32).ToArray<byte>();
        using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(passPhrase, array1, 1000))
        {
          byte[] bytes = rfc2898DeriveBytes.GetBytes(16);
          using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
          {
            rijndaelManaged.BlockSize = 128;
            rijndaelManaged.Mode = CipherMode.CBC;
            rijndaelManaged.Padding = PaddingMode.PKCS7;
            using (ICryptoTransform decryptor = rijndaelManaged.CreateDecryptor(bytes, array2))
            {
              using (MemoryStream memoryStream = new MemoryStream(array3))
              {
                using (CryptoStream cryptoStream = new CryptoStream((Stream) memoryStream, decryptor, CryptoStreamMode.Read))
                {
                  byte[] numArray = new byte[array3.Length];
                  int count = cryptoStream.Read(numArray, 0, numArray.Length);
                  memoryStream.Close();
                  cryptoStream.Close();
                  return Encoding.UTF8.GetString(numArray, 0, count);
                }
              }
            }
          }
        }
      }
      catch (Exception ex)
      {
        return "";
      }
    }

    private static byte[] Generate128BitsOfRandomEntropy()
    {
      byte[] data = new byte[16];
      using (RNGCryptoServiceProvider cryptoServiceProvider = new RNGCryptoServiceProvider())
        cryptoServiceProvider.GetBytes(data);
      return data;
    }
  }
}
