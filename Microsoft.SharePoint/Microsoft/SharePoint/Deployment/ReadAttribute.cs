using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017F1 RID: 6129
	internal class ReadAttribute
	{
		// Token: 0x0600FD6B RID: 64875 RVA: 0x0063C4D4 File Offset: 0x0063A6D4
		public static void Bytes(XmlReader xr, string strAttr, out byte[] bData, bool bRequired, byte[] bDefault, string strError)
		{
			string attribute;
			if ((attribute = xr.GetAttribute(strAttr)) != null)
			{
				bData = Convert.FromBase64String(attribute);
				return;
			}
			if (!bRequired)
			{
				bData = bDefault;
				return;
			}
			throw new SPException(SPResource.GetString(strError, new object[0]));
		}

		// Token: 0x0600FD6C RID: 64876 RVA: 0x0063C510 File Offset: 0x0063A710
		public static void Int32(XmlReader xr, string strAttr, out int i, bool bRequired, int iDefault, string strError)
		{
			string attribute;
			if ((attribute = xr.GetAttribute(strAttr)) != null)
			{
				i = Convert.ToInt32(attribute, CultureInfo.InvariantCulture);
				return;
			}
			if (!bRequired)
			{
				i = iDefault;
				return;
			}
			throw new SPException(SPResource.GetString(strError, new object[0]));
		}

		// Token: 0x0600FD6D RID: 64877 RVA: 0x0063C550 File Offset: 0x0063A750
		public static void String(XmlReader xr, string strAttr, out string str, bool bRequired, string strDefault, string strError)
		{
			string attribute;
			if ((attribute = xr.GetAttribute(strAttr)) != null)
			{
				str = attribute;
				return;
			}
			if (!bRequired)
			{
				str = strDefault;
				return;
			}
			throw new SPException(SPResource.GetString(strError, new object[0]));
		}

		// Token: 0x0600FD6E RID: 64878 RVA: 0x0063C588 File Offset: 0x0063A788
		public static void Guid(XmlReader xr, string strAttr, out Guid g, bool bRequired, Guid gDefault, string strError)
		{
			string attribute;
			if ((attribute = xr.GetAttribute(strAttr)) != null)
			{
				g = new Guid(attribute);
				return;
			}
			if (!bRequired)
			{
				g = gDefault;
				return;
			}
			throw new SPException(SPResource.GetString(strError, new object[0]));
		}

		// Token: 0x0600FD6F RID: 64879 RVA: 0x0063C5CC File Offset: 0x0063A7CC
		public static void Boolean(XmlReader xr, string strAttr, out bool b, bool bRequired, bool bDefault, string strError)
		{
			string attribute;
			if ((attribute = xr.GetAttribute(strAttr)) != null)
			{
				b = Convert.ToBoolean(attribute, CultureInfo.InvariantCulture);
				return;
			}
			if (!bRequired)
			{
				b = bDefault;
				return;
			}
			throw new SPException(SPResource.GetString(strError, new object[0]));
		}

		// Token: 0x0600FD70 RID: 64880 RVA: 0x0063C60C File Offset: 0x0063A80C
		public static void Ulong(XmlReader xr, string strAttr, out ulong ul, bool bRequired, ulong ulDefault, string strError)
		{
			string attribute;
			if ((attribute = xr.GetAttribute(strAttr)) != null)
			{
				ul = Convert.ToUInt64(attribute, CultureInfo.InvariantCulture);
				return;
			}
			if (!bRequired)
			{
				ul = ulDefault;
				return;
			}
			throw new SPException(SPResource.GetString(strError, new object[0]));
		}
	}
}
