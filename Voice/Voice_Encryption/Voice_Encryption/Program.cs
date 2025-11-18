namespace Voice_Encryption
{
    using System;
    using System.IO;
    using System.Security.Cryptography;
    internal class Program
    {
        public static void DecryptWav(string inputEncryptedPath, string outputWavPath, string password)
        {
            using (var fs = new FileStream(inputEncryptedPath, FileMode.Open))
            using (var br = new BinaryReader(fs))
            {
                byte[] salt = br.ReadBytes(16);
                byte[] iv = br.ReadBytes(16);
                int encryptedLength = br.ReadInt32();
                byte[] encryptedAudio = br.ReadBytes(encryptedLength);

                byte[] key = PBKDF2(password, salt, 100000, 32);
                byte[] decryptedAudio = AesDecrypt(encryptedAudio, key, iv);

                // بازسازی فایل WAV
                using (var outFs = new FileStream(outputWavPath, FileMode.Create))
                {
                    outFs.Write(decryptedAudio, 0, decryptedAudio.Length);
                }
            }

            Console.WriteLine("decrypted and saved to drive C:\\.");
            Console.ReadLine();
        }
        static byte[] AesDecrypt(byte[] data, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var decryptor = aes.CreateDecryptor())
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(data, 0, data.Length);
                    }
                    return ms.ToArray();
                }
            }
        }
    public static void EncryptWav(string inputWavPath, string outputEncryptedPath, string password)
        {
            byte[] salt = GenerateRandomSalt();
            byte[] key = PBKDF2(password, salt, 100000, 32); // 256-bit key
            byte[] iv = GenerateRandomIV();

            byte[] wavBytes = File.ReadAllBytes(inputWavPath);

            byte[] audioData = new byte[wavBytes.Length];
            Array.Copy(wavBytes, 0, audioData, 0, audioData.Length);

            // رمزنگاری فقط داده‌های صوتی
            byte[] encryptedAudio = AesEncrypt(audioData, key, iv);

            using (var fs = new FileStream(outputEncryptedPath, FileMode.Create))
            using (var bw = new BinaryWriter(fs))
            {
                bw.Write(salt);                    // 16 بایت
                bw.Write(iv);                      // 16 بایت
                bw.Write(encryptedAudio.Length);   // طول داده رمز شده
                bw.Write(encryptedAudio);
            }

            Console.WriteLine("Encrypted and saved to drive C:\\.");
            Console.ReadLine();
        }
        static byte[] PBKDF2(string password, byte[] salt, int iterations, int keyLength)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return pbkdf2.GetBytes(keyLength);
        }

        static byte[] GenerateRandomSalt() => RandomNumberGenerator.GetBytes(16);
        static byte[] GenerateRandomIV() => RandomNumberGenerator.GetBytes(16);
        static byte[] AesEncrypt(byte[] data, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var encryptor = aes.CreateEncryptor())
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(data, 0, data.Length);
                    }
                    return ms.ToArray();
                }
            }
        }

        static void Main(string[] args)
        {
        Begin:
            Console.Title = "Developed by Mr Touraj Ostovari | Year 2025";
            Console.WriteLine("Choose your option 1. Encrypt Sound 2. Decrypt Sound 3. Exit");
            int ans =  int.Parse(Console.ReadLine());
            switch (ans)
            {
                case 1:
                    {
                        Console.WriteLine("Enter sound path address:");
                        string str1 = Console.ReadLine();
                        Console.WriteLine("Enter Password?");
                        string psw1 = Console.ReadLine();
                        EncryptWav(str1, "D:\\EncryptedSound" + System.IO.Path.GetExtension(str1), psw1);
                        goto Begin;
                    }
                    break;
                case 2:
                    Console.WriteLine("Enter sound path address to decrypt:");
                    string str = Console.ReadLine();
                    Console.WriteLine("Enter Password?");
                    string psw = Console.ReadLine();
                    DecryptWav(str, "D:\\decryptedSound" + System.IO.Path.GetExtension(str), psw);
                    goto Begin;
                    break;
                default:
                    Environment.Exit(0);
                    break;
            }
        }
    }

 }
