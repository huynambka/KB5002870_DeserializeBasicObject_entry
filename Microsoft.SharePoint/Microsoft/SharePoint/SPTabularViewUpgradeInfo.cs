using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020016FB RID: 5883
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTabularViewUpgradeInfo
	{
		// Token: 0x0600F057 RID: 61527 RVA: 0x005E2302 File Offset: 0x005E0502
		public SPTabularViewUpgradeInfo(Guid featureID, int baseViewID)
		{
			this.m_featureID = new Guid?(featureID);
			this.m_listTemplateID = null;
			this.m_baseViewID = baseViewID;
			if (!this.HasValidParameters)
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x0600F058 RID: 61528 RVA: 0x005E2337 File Offset: 0x005E0537
		public SPTabularViewUpgradeInfo(int listTemplateID, int baseViewID)
		{
			this.m_featureID = null;
			this.m_listTemplateID = new int?(listTemplateID);
			this.m_baseViewID = baseViewID;
			if (!this.HasValidParameters)
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x0600F059 RID: 61529 RVA: 0x005E236C File Offset: 0x005E056C
		public SPTabularViewUpgradeInfo(Guid featureID, int listTemplateID, int baseViewID)
		{
			this.m_featureID = new Guid?(featureID);
			this.m_listTemplateID = new int?(listTemplateID);
			this.m_baseViewID = baseViewID;
			if (!this.HasValidParameters)
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x170049AB RID: 18859
		// (get) Token: 0x0600F05A RID: 61530 RVA: 0x005E23A1 File Offset: 0x005E05A1
		internal bool HasValidParameters
		{
			get
			{
				return (this.ValidFeatureID || this.ValidListTemplateID) && this.ValidBaseViewID;
			}
		}

		// Token: 0x170049AC RID: 18860
		// (get) Token: 0x0600F05B RID: 61531 RVA: 0x005E23BB File Offset: 0x005E05BB
		internal bool ValidFeatureID
		{
			get
			{
				return this.m_featureID != null && this.m_featureID.Value != Guid.Empty;
			}
		}

		// Token: 0x170049AD RID: 18861
		// (get) Token: 0x0600F05C RID: 61532 RVA: 0x005E23E1 File Offset: 0x005E05E1
		internal bool ValidListTemplateID
		{
			get
			{
				return this.m_listTemplateID != null && this.m_listTemplateID.Value > 0;
			}
		}

		// Token: 0x170049AE RID: 18862
		// (get) Token: 0x0600F05D RID: 61533 RVA: 0x005E2400 File Offset: 0x005E0600
		internal bool ValidBaseViewID
		{
			get
			{
				return this.m_baseViewID >= 0;
			}
		}

		// Token: 0x0600F05E RID: 61534 RVA: 0x005E2410 File Offset: 0x005E0610
		internal string BuildListClause()
		{
			StringBuilder stringBuilder = null;
			if (this.ValidListTemplateID)
			{
				stringBuilder = new StringBuilder("AllLists.tp_ServerTemplate=");
				stringBuilder.Append(this.m_listTemplateID.Value.ToString(NumberFormatInfo.InvariantInfo));
			}
			else if (this.ValidFeatureID)
			{
				stringBuilder = new StringBuilder("AllLists.tp_FeatureId='");
				stringBuilder.Append(this.m_featureID.Value.ToString("D"));
				stringBuilder.Append("'");
			}
			if (stringBuilder != null)
			{
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0600F05F RID: 61535 RVA: 0x005E24A0 File Offset: 0x005E06A0
		internal string BuildViewClause()
		{
			StringBuilder stringBuilder = new StringBuilder("AllWebParts.tp_BaseViewID=");
			stringBuilder.Append(this.m_baseViewID.ToString(NumberFormatInfo.InvariantInfo));
			return stringBuilder.ToString();
		}

		// Token: 0x04009613 RID: 38419
		private Guid? m_featureID;

		// Token: 0x04009614 RID: 38420
		private int? m_listTemplateID;

		// Token: 0x04009615 RID: 38421
		private int m_baseViewID;
	}
}
