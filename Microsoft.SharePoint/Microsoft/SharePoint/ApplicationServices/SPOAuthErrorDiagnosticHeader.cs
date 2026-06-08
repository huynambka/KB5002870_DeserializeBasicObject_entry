using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001009 RID: 4105
	[DataContract]
	internal class SPOAuthErrorDiagnosticHeader
	{
		// Token: 0x1700329B RID: 12955
		// (get) Token: 0x0600A692 RID: 42642 RVA: 0x0043A051 File Offset: 0x00438251
		// (set) Token: 0x0600A693 RID: 42643 RVA: 0x0043A059 File Offset: 0x00438259
		[DataMember(Name = "", Order = 1, EmitDefaultValue = false)]
		public string ErrorCode { get; private set; }

		// Token: 0x1700329C RID: 12956
		// (get) Token: 0x0600A694 RID: 42644 RVA: 0x0043A062 File Offset: 0x00438262
		// (set) Token: 0x0600A695 RID: 42645 RVA: 0x0043A06A File Offset: 0x0043826A
		[DataMember(Name = "reason", Order = 2, EmitDefaultValue = false)]
		public string Description { get; private set; }

		// Token: 0x1700329D RID: 12957
		// (get) Token: 0x0600A696 RID: 42646 RVA: 0x0043A073 File Offset: 0x00438273
		// (set) Token: 0x0600A697 RID: 42647 RVA: 0x0043A07B File Offset: 0x0043827B
		[DataMember(Name = "category", Order = 3, EmitDefaultValue = false)]
		public string Category { get; private set; }

		// Token: 0x0600A698 RID: 42648 RVA: 0x0043A084 File Offset: 0x00438284
		public SPOAuthErrorDiagnosticHeader(SPOAuthException errorProvider)
		{
			this.ErrorCode = errorProvider.ErrorCode.ToString(CultureInfo.InvariantCulture);
			this.Description = errorProvider.Description;
			this.Category = errorProvider.Category.ToString();
		}

		// Token: 0x0600A699 RID: 42649 RVA: 0x0043A0D0 File Offset: 0x004382D0
		internal string Serialize()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.ErrorCode);
			if (!string.IsNullOrWhiteSpace(this.Description))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ";reason={0}", new object[] { SPOAuthHttpChallenge.EncodeForBearerChallenge(this.Description) });
			}
			if (!string.IsNullOrWhiteSpace(this.Category))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ";category={0}", new object[] { SPOAuthHttpChallenge.EncodeForBearerChallenge(this.Category) });
			}
			return stringBuilder.ToString();
		}
	}
}
