using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace QuizApp.Models
{
    public class crypt
    {
         public  static string  Encrypt(string toEncypt, bool useHasing)
        {
            byte[] keyArray;
            byte[] toEncyptArray = UTF8Encoding.UTF8.GetBytes(toEncypt);

            System.Configuration.AppSettingsReader settingreader = new System.Configuration.AppSettingsReader();

            string key = (string)settingreader.GetValue("SecurityKey", typeof(String));

            if (useHasing)
            {
                MD5CryptoServiceProvider hasmd5 = new MD5CryptoServiceProvider();
                keyArray = hasmd5.ComputeHash((UTF8Encoding.UTF8.GetBytes(key)));

                hasmd5.Clear();


            }

            else
            {
                keyArray = UTF8Encoding.UTF8.GetBytes(key);
             
            }
            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;


            ICryptoTransform cTransform = tdes.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncyptArray, 0, toEncyptArray.Length);
            tdes.Clear();

            return Convert.ToBase64String(resultArray, 0, resultArray.Length);

        }

    }
}