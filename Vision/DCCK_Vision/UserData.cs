using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace DCCK_Vision
{
    [XmlRootAttribute("UserData")]
    public class UserData
    {
        
        /// <summary>
        /// Default constructor for this class (required for serialization).
        /// </summary>
        public UserData()
        {
        }

        // Set this 'DateTimeValue' field to be an attribute of the root node.
        [XmlAttributeAttribute(DataType = "date")]
        public System.DateTime DateTimeValue;

        // By NOT specifing any custom Metadata Attributes, fields will be created
        // as an element by default.
        public string Administrator;
        public string Operator;
    }
}
