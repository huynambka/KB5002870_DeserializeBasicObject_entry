using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x02002449 RID: 9289
	internal class SPWebhookProperties
	{
		// Token: 0x06016DA4 RID: 93604 RVA: 0x008B9858 File Offset: 0x008B7A58
		public SPWebhookProperties()
		{
			this.Id = Guid.NewGuid();
			this.UserId = -1;
			this.ExpirationDateTime = DateTime.UtcNow.AddDays(180.0);
		}

		// Token: 0x17006D9C RID: 28060
		// (get) Token: 0x06016DA5 RID: 93605 RVA: 0x008B9899 File Offset: 0x008B7A99
		// (set) Token: 0x06016DA6 RID: 93606 RVA: 0x008B98A1 File Offset: 0x008B7AA1
		public int UserId { get; set; }

		// Token: 0x17006D9D RID: 28061
		// (get) Token: 0x06016DA7 RID: 93607 RVA: 0x008B98AA File Offset: 0x008B7AAA
		// (set) Token: 0x06016DA8 RID: 93608 RVA: 0x008B98B4 File Offset: 0x008B7AB4
		public string Resource
		{
			get
			{
				return this.resourceData;
			}
			set
			{
				int num = 60;
				if (value != null && value.Length > num)
				{
					throw new ArgumentException("resourceData");
				}
				this.resourceData = value;
			}
		}

		// Token: 0x17006D9E RID: 28062
		// (get) Token: 0x06016DA9 RID: 93609 RVA: 0x008B98E2 File Offset: 0x008B7AE2
		// (set) Token: 0x06016DAA RID: 93610 RVA: 0x008B98EC File Offset: 0x008B7AEC
		public string Context
		{
			get
			{
				return this.context;
			}
			set
			{
				int num = 80;
				if (value != null && value.Length > num)
				{
					throw new ArgumentException("clientState");
				}
				this.context = value;
			}
		}

		// Token: 0x17006D9F RID: 28063
		// (get) Token: 0x06016DAB RID: 93611 RVA: 0x008B991A File Offset: 0x008B7B1A
		// (set) Token: 0x06016DAC RID: 93612 RVA: 0x008B9922 File Offset: 0x008B7B22
		public Guid Id { get; set; }

		// Token: 0x17006DA0 RID: 28064
		// (get) Token: 0x06016DAD RID: 93613 RVA: 0x008B992B File Offset: 0x008B7B2B
		// (set) Token: 0x06016DAE RID: 93614 RVA: 0x008B9933 File Offset: 0x008B7B33
		public Guid TenantId { get; set; }

		// Token: 0x17006DA1 RID: 28065
		// (get) Token: 0x06016DAF RID: 93615 RVA: 0x008B993C File Offset: 0x008B7B3C
		// (set) Token: 0x06016DB0 RID: 93616 RVA: 0x008B9944 File Offset: 0x008B7B44
		public DateTime ExpirationDateTime { get; set; }

		// Token: 0x06016DB1 RID: 93617 RVA: 0x008B9950 File Offset: 0x008B7B50
		public void DeserializeFromString(string data)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, string> dictionary = null;
			try
			{
				dictionary = javaScriptSerializer.Deserialize<Dictionary<string, string>>(data);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendExceptionTag(17313856U, ULSCat.msoulscat_WSS_General, ex, "Failed to deserialize web hook properties.", new object[0]);
				throw;
			}
			catch (ArgumentException ex2)
			{
				ULS.SendExceptionTag(17313857U, ULSCat.msoulscat_WSS_General, ex2, "Failed to deserialize web hook properties.", new object[0]);
				throw;
			}
			if (dictionary != null)
			{
				if (dictionary.ContainsKey("UId"))
				{
					this.UserId = int.Parse(dictionary["UId"], CultureInfo.InvariantCulture);
				}
				if (dictionary.ContainsKey("Id"))
				{
					this.Id = new Guid(dictionary["Id"]);
				}
				if (dictionary.ContainsKey("TId"))
				{
					this.TenantId = new Guid(dictionary["TId"]);
				}
				if (dictionary.ContainsKey("Rs"))
				{
					this.Resource = dictionary["Rs"];
				}
				if (dictionary.ContainsKey("Ctx"))
				{
					this.context = dictionary["Ctx"];
				}
				if (dictionary.ContainsKey("Exp"))
				{
					long num;
					if (long.TryParse(dictionary["Exp"], out num))
					{
						this.ExpirationDateTime = DateTime.FromBinary(num);
						return;
					}
					ULS.SendTraceTag(18367193U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to parse expiration date/time value [{0}].  Falling back to default expiration date/time.", new object[] { dictionary["Exp"] });
				}
			}
		}

		// Token: 0x06016DB2 RID: 93618 RVA: 0x008B9AD8 File Offset: 0x008B7CD8
		public bool TryDeserializeFromString(string data)
		{
			bool flag = false;
			try
			{
				this.DeserializeFromString(data);
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(18986140U, ULSCat.msoulscat_WSS_General, ex, "Failed to deserialize web hook properties.  Ignoring exception.", new object[0]);
			}
			return flag;
		}

		// Token: 0x06016DB3 RID: 93619 RVA: 0x008B9B24 File Offset: 0x008B7D24
		public string SerializeToString()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["UId"] = this.UserId.ToString(CultureInfo.InvariantCulture);
			dictionary["Id"] = this.Id.ToString();
			dictionary["TId"] = this.TenantId.ToString();
			dictionary["Ctx"] = this.Context;
			dictionary["Rs"] = this.Resource;
			dictionary["Exp"] = this.ExpirationDateTime.ToUniversalTime().ToBinary().ToString(CultureInfo.InvariantCulture);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string text = javaScriptSerializer.Serialize(dictionary);
			if (text.Length > 256)
			{
				ULS.SendTraceTag(23953423U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "receiver data string size exceeds the limit");
				throw new InvalidOperationException("The serialized webhook data is too long, and would have been truncated.");
			}
			return text;
		}

		// Token: 0x0400E985 RID: 59781
		private const int MaxSerializedLength = 256;

		// Token: 0x0400E986 RID: 59782
		private const string USERID_KEY = "UId";

		// Token: 0x0400E987 RID: 59783
		private const string ID_KEY = "Id";

		// Token: 0x0400E988 RID: 59784
		private const string TENANT_ID_KEY = "TId";

		// Token: 0x0400E989 RID: 59785
		private const string RESOURCE_KEY = "Rs";

		// Token: 0x0400E98A RID: 59786
		private const string CONTEXT_KEY = "Ctx";

		// Token: 0x0400E98B RID: 59787
		private const string EXPIRATIONDATETIME_KEY = "Exp";

		// Token: 0x0400E98C RID: 59788
		private string context;

		// Token: 0x0400E98D RID: 59789
		private string resourceData;
	}
}
