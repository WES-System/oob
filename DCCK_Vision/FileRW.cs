using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Collections;

namespace DCCK_Vision
{
    class TextFileRW
    {
        public static bool Write(string path, string data)
        {
            try
            {
                if(!Directory .Exists (Globals .AppNameDir +"\\Data"))
                {
                    Directory .CreateDirectory (Globals .AppNameDir +"\\Data");
                }
                FileStream fs = new FileStream(path, FileMode.Create);  //定义文件路径、格式、操作
                byte[] bytedatalist = new UTF8Encoding().GetBytes(data);//获得字节数组
               // long dataLong = System.Text.Encoding.Default.GetByteCount(data);
                fs.Seek(0, SeekOrigin.Begin);
                fs.Write(bytedatalist, 0, bytedatalist.Length);         //开始写入
                fs.Flush();                                             //清空缓冲区
                fs.Close();                                             //关闭流
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static List<string> Read(string path)
        {
            List<string> LineList = new List<string>();
            try
            {
                if (File.Exists(path))
                {
                    StreamReader objReader = new StreamReader(path, System.Text.Encoding.GetEncoding("GB2312"));       //定义文件路径，中文系统
                    string data = objReader.ReadToEnd().Trim();
                    string[] str=data .Split ('*');
                    foreach (string str1 in str)
                        LineList.Add(str1);
                    objReader.Close();                                     //关闭读取
                    return LineList;                                       //返回读取的数据
                }
                else
                {
                    return LineList;  
                }
            }
            catch
            {
                return LineList;  
            }
        }
    }
}
