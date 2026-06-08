using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200141D RID: 5149
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldUrlValue", ValueObject = true, ServerTypeId = "{FA8B44AF-7B43-43f2-904A-BD319497011E}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPFieldUrlValue
	{
		// Token: 0x0600CEB7 RID: 52919 RVA: 0x0052927F File Offset: 0x0052747F
		public SPFieldUrlValue()
		{
		}

		// Token: 0x0600CEB8 RID: 52920 RVA: 0x00529287 File Offset: 0x00527487
		public SPFieldUrlValue(string fieldValue)
		{
			this.SPFieldUrlValueConstructor(fieldValue);
		}

		// Token: 0x0600CEB9 RID: 52921 RVA: 0x00529296 File Offset: 0x00527496
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPFieldUrlValue(SPResourcePath path)
		{
			if (SPResourcePath.IsNullOrEmpty(path))
			{
				return;
			}
			this.SPFieldUrlValueConstructor(SPHttpUtility.UrlPathEncode(path.DecodedUrl, false));
		}

		// Token: 0x0600CEBA RID: 52922 RVA: 0x005292BC File Offset: 0x005274BC
		private void SPFieldUrlValueConstructor(string fieldValue)
		{
			if (string.IsNullOrEmpty(fieldValue))
			{
				return;
			}
			int i;
			for (i = 0; i < fieldValue.Length; i++)
			{
				if (fieldValue[i] == ',')
				{
					if (i == fieldValue.Length - 1)
					{
						fieldValue = fieldValue.Substring(0, fieldValue.Length - 1);
						break;
					}
					if (i + 1 < fieldValue.Length && fieldValue[i + 1] == ' ')
					{
						break;
					}
					i++;
				}
			}
			if (i < fieldValue.Length)
			{
				this.m_url = fieldValue.Substring(0, i);
				this.m_url = this.m_url.Replace(",,", ",");
				i += 2;
				if (i < fieldValue.Length)
				{
					this.m_description = fieldValue.Substring(i, fieldValue.Length - i);
					return;
				}
			}
			else
			{
				this.m_url = fieldValue.Replace(",,", ",");
				this.m_description = fieldValue.Replace(",,", ",");
			}
		}

		// Token: 0x17003EAB RID: 16043
		// (get) Token: 0x0600CEBB RID: 52923 RVA: 0x005293A9 File Offset: 0x005275A9
		// (set) Token: 0x0600CEBC RID: 52924 RVA: 0x005293B1 File Offset: 0x005275B1
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be an URL of the absolute or server relative form")]
		public string Url
		{
			get
			{
				return this.m_url;
			}
			set
			{
				if (SPUtility.StsCompareStrings(this.m_url, this.m_description))
				{
					this.m_url = value;
					this.m_description = value;
					return;
				}
				this.m_url = value;
			}
		}

		// Token: 0x17003EAC RID: 16044
		// (get) Token: 0x0600CEBD RID: 52925 RVA: 0x005293DC File Offset: 0x005275DC
		// (set) Token: 0x0600CEBE RID: 52926 RVA: 0x005293E4 File Offset: 0x005275E4
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallable]
		public string Description
		{
			get
			{
				return this.m_description;
			}
			set
			{
				this.m_description = value;
			}
		}

		// Token: 0x0600CEBF RID: 52927 RVA: 0x005293F0 File Offset: 0x005275F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			if (string.IsNullOrEmpty(this.m_url) && string.IsNullOrEmpty(this.m_description))
			{
				return string.Empty;
			}
			if (this.m_url.EndsWith(","))
			{
				this.m_url = this.m_url.Substring(0, this.m_url.Length - 1);
			}
			return this.m_url.Replace(",", ",,") + ", " + this.m_description;
		}

		// Token: 0x0400842C RID: 33836
		private const string delimiter = ", ";

		// Token: 0x0400842D RID: 33837
		private string m_url;

		// Token: 0x0400842E RID: 33838
		private string m_description;
	}
}
