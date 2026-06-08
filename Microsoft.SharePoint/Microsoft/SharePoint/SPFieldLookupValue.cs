using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200141E RID: 5150
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldLookupValue", ServerTypeId = "f1d34cc0-9b50-4a78-be78-d5facfcccfb7", ValueObject = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldLookupValue
	{
		// Token: 0x0600CEC0 RID: 52928 RVA: 0x00529473 File Offset: 0x00527673
		public SPFieldLookupValue()
		{
		}

		// Token: 0x0600CEC1 RID: 52929 RVA: 0x0052947C File Offset: 0x0052767C
		public SPFieldLookupValue(string fieldValue)
		{
			if (string.IsNullOrEmpty(fieldValue))
			{
				return;
			}
			if (fieldValue == "***")
			{
				this.m_secretFieldValue = true;
				return;
			}
			int num = fieldValue.IndexOf(";#", StringComparison.Ordinal);
			if (num < 0)
			{
				this.m_lookupId = this.ParseLookupId(fieldValue);
				this.m_lookupValue = string.Empty;
				return;
			}
			this.m_lookupId = this.ParseLookupId(fieldValue.Substring(0, num));
			num += 2;
			if (num < fieldValue.Length)
			{
				try
				{
					this.m_lookupValue = fieldValue.Substring(num, fieldValue.Length - num);
				}
				catch (ArgumentOutOfRangeException)
				{
					ULS.SendTraceTag(18494403U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "SPFieldLookupValue method. fieldValue SubString extraction failed. idx = {0}, fieldValue = {1}", new object[]
					{
						num.ToString(),
						fieldValue
					});
					throw;
				}
			}
		}

		// Token: 0x0600CEC2 RID: 52930 RVA: 0x00529550 File Offset: 0x00527750
		public SPFieldLookupValue(int lookupId, string lookupValue)
		{
			this.m_lookupId = lookupId;
			this.m_lookupValue = lookupValue;
		}

		// Token: 0x17003EAD RID: 16045
		// (get) Token: 0x0600CEC3 RID: 52931 RVA: 0x00529566 File Offset: 0x00527766
		// (set) Token: 0x0600CEC4 RID: 52932 RVA: 0x0052956E File Offset: 0x0052776E
		[ClientCallable]
		public int LookupId
		{
			get
			{
				return this.m_lookupId;
			}
			set
			{
				this.m_lookupId = value;
				this.m_lookupValue = null;
			}
		}

		// Token: 0x17003EAE RID: 16046
		// (get) Token: 0x0600CEC5 RID: 52933 RVA: 0x0052957E File Offset: 0x0052777E
		// (set) Token: 0x0600CEC6 RID: 52934 RVA: 0x00529594 File Offset: 0x00527794
		[ClientCallableProperty(SetProperty = false)]
		public virtual string LookupValue
		{
			get
			{
				if (this.IsSecretFieldValue)
				{
					return "***";
				}
				return this.m_lookupValue;
			}
			protected set
			{
				this.m_lookupValue = value;
			}
		}

		// Token: 0x0600CEC7 RID: 52935 RVA: 0x0052959D File Offset: 0x0052779D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			if (this.IsSecretFieldValue)
			{
				return "***";
			}
			if (this.m_lookupId == 0)
			{
				return null;
			}
			return this.m_lookupId.ToString(SPCodeReader.FormatProvider) + ";#" + this.m_lookupValue;
		}

		// Token: 0x17003EAF RID: 16047
		// (get) Token: 0x0600CEC8 RID: 52936 RVA: 0x005295D7 File Offset: 0x005277D7
		internal bool IsSecretFieldValue
		{
			get
			{
				return this.m_secretFieldValue;
			}
		}

		// Token: 0x0600CEC9 RID: 52937 RVA: 0x005295E0 File Offset: 0x005277E0
		private int ParseLookupId(string fieldValue)
		{
			int num;
			if (!int.TryParse(fieldValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
			{
				throw new ArgumentException(fieldValue);
			}
			return num;
		}

		// Token: 0x0400842F RID: 33839
		private const string delimiter = ";#";

		// Token: 0x04008430 RID: 33840
		private int m_lookupId;

		// Token: 0x04008431 RID: 33841
		private string m_lookupValue;

		// Token: 0x04008432 RID: 33842
		private bool m_secretFieldValue;
	}
}
