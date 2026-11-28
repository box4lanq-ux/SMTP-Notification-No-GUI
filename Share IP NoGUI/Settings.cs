using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using Ini;

namespace SMTPMessNoGui
{
    class Settings
    {
        
        //private IniFile _ini;
        public Settings()
        {
            
            Read(Keys.ApplicationWord, Keys.NameWord, Keys.AppName);
            Read(Keys.ApplicationWord, Keys.EmptyValWord, Keys.EmptyValue);
        }

        /// <summary>
        /// read and init
        /// </summary>
        /// <param name="section"></param>
        /// <param name="name"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public string Read(string section, string name, string defaultValue)
        {
            
            
            //if (!string.IsNullOrEmpty(iniValue))
            //{
            //    return iniValue.Replace("\n",string.Empty);
            //}

            //_ini.IniWriteValue(section, name, defaultValue);
            return defaultValue;
        } 
        
        /// <summary>
        /// write
        /// </summary>
        /// <param name="section"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public void Write(string section, string name, string value)
        {
            
            //_ini.IniWriteValue(section, name, value);

            return;
        }


       

    }
}
