
#region Using Statements

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Security.Authentication;
using System.Xml.Serialization;
using System.IO;

#endregion

namespace DCCK_Vision
{

    /// <summary>
    /// The LoginWork class
    /// Here doing hashing, saving, loading the user data
    /// doing login user
    /// </summary>
    public static class LoginWork
    {

        #region Fields & Properties

        //this field should set in settings application
        private static string _FileName = @"UserData.xml";

        // the user data who is logged
        private static UserData _user = new UserData();
        public static UserData User
        {
            get { return _user; }
        }

        //the login flag (true if the user is logged)
        private static bool _Logged;
        public static bool Logged
        {
            get { return _Logged; }
        }

        #endregion

        #region Private Procedures

        /// <summary>
        /// Load  from the file registered users data 
        /// </summary>
        /// <returns></returns>
        private static UserData Load()
        {

            UserData returnUserData = new UserData();

            if (File.Exists(_FileName))
            {
                using (Stream fileStream = File.OpenRead(_FileName))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(UserData));
                    returnUserData = (UserData)serializer.Deserialize(fileStream);
                }
            }
            else
            {
                throw new ApplicationException("没有找到密码");
            }

            return returnUserData;
        }

        #endregion

        #region Public Procedures
        /// <summary>
        /// The hash function
        /// returns the hash as a 32-character, hexadecimal-formatted string
        /// for more information see ms-help
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string HashString(string s)
        {
            //encode string to the array of bytes
            byte[] data = Encoding.Default.GetBytes(s);

            //hashing
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] result = md5.ComputeHash(data);

            //do hexadecimal-formatted string
            StringBuilder sb = new StringBuilder();
            foreach (byte item in result)
            {
                sb.Append(item.ToString("X"));
            }

            return sb.ToString();

        }

        public static void Initialization()
        {
            _user = Load();
        }



        /// <summary>
        /// Saving the new user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public static bool Save(string user, string password)
        {
            if (user == "Administrator")
            {
                _user.Administrator = HashString(password);
            }
            else
            {
                _user.Operator = HashString(password);
            }
            using (Stream fileStream = File.Create(_FileName))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(UserData));
                _user.DateTimeValue = DateTime.Now;
                serializer.Serialize(fileStream, _user);
            }

            return true;
        }

        /// <summary>
        /// Check the nikname and the password in the users list
        /// </summary>
        /// <param name="NikName"></param>
        /// <param name="Password"></param>
        public static void DoLogin(string user, string Password)
        {

            Globals.Login = Globals.LoginLevel.Administrator;
            _Logged = true;


            //if (user.Trim() == "Administrator")
            //{
            //    if (_user.Administrator == HashString(Password))
            //    {
            //        Globals.Login = Globals.LoginLevel.Administrator;
            //        _Logged = true;
            //    }
            //    else
            //    {
            //        Globals.Login = Globals.LoginLevel.Operator;
            //        _Logged = false;
            //    }
            //}
            //else
            //{
            //    if (_user.Operator == HashString(Password))
            //    {
            //        Globals.Login = Globals.LoginLevel.Operator;
            //        _Logged = true;
            //    }
            //    else
            //    {
            //        _Logged = false;
            //    }
            //}
        }

        #endregion

    }
}
