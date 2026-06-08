using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200073B RID: 1851
	public class SPCapability
	{
		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x0600483F RID: 18495 RVA: 0x00237BB5 File Offset: 0x00235DB5
		// (set) Token: 0x06004840 RID: 18496 RVA: 0x00237BBD File Offset: 0x00235DBD
		public string Name { get; private set; }

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x06004841 RID: 18497 RVA: 0x00237BC6 File Offset: 0x00235DC6
		// (set) Token: 0x06004842 RID: 18498 RVA: 0x00237BCE File Offset: 0x00235DCE
		public SPCapabilityStatus Status { get; private set; }

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x06004843 RID: 18499 RVA: 0x00237BD7 File Offset: 0x00235DD7
		// (set) Token: 0x06004844 RID: 18500 RVA: 0x00237BDF File Offset: 0x00235DDF
		public string Message { get; private set; }

		// Token: 0x06004845 RID: 18501 RVA: 0x00237BE8 File Offset: 0x00235DE8
		public SPCapability(string name, SPCapabilityStatus capabilityStatus, string message)
			: this(Guid.Empty.ToString(), name, null, capabilityStatus, SPCapabilityType.Capability, message)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2433228U, ULSCat.msoulscat_WSS_AppMarketplace, "name", typeof(ArgumentNullException));
			}
			if (capabilityStatus == SPCapabilityStatus.Disabled && string.IsNullOrWhiteSpace(message))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2433229U, ULSCat.msoulscat_WSS_AppMarketplace, "message", typeof(ArgumentException));
			}
		}

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x06004846 RID: 18502 RVA: 0x00237C63 File Offset: 0x00235E63
		// (set) Token: 0x06004847 RID: 18503 RVA: 0x00237C6B File Offset: 0x00235E6B
		internal string ID { get; private set; }

		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x06004848 RID: 18504 RVA: 0x00237C74 File Offset: 0x00235E74
		// (set) Token: 0x06004849 RID: 18505 RVA: 0x00237C7C File Offset: 0x00235E7C
		internal Version Version { get; private set; }

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x0600484A RID: 18506 RVA: 0x00237C85 File Offset: 0x00235E85
		// (set) Token: 0x0600484B RID: 18507 RVA: 0x00237C8D File Offset: 0x00235E8D
		internal SPCapabilityType Type { get; private set; }

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x0600484C RID: 18508 RVA: 0x00237C96 File Offset: 0x00235E96
		// (set) Token: 0x0600484D RID: 18509 RVA: 0x00237C9E File Offset: 0x00235E9E
		internal List<SPCapability> SubCapabilities { get; private set; }

		// Token: 0x0600484E RID: 18510 RVA: 0x00237CA7 File Offset: 0x00235EA7
		internal SPCapability(Guid id, string name, Version version, SPCapabilityStatus status)
			: this(id.ToString("B"), name, version, status)
		{
		}

		// Token: 0x0600484F RID: 18511 RVA: 0x00237CBF File Offset: 0x00235EBF
		internal SPCapability(string id, string name, Version version, SPCapabilityStatus status)
			: this(id, name, version, status, SPCapabilityType.Unknown)
		{
		}

		// Token: 0x06004850 RID: 18512 RVA: 0x00237CCD File Offset: 0x00235ECD
		internal SPCapability(Guid id, string name, Version version, SPCapabilityStatus status, SPCapabilityType type)
			: this(id.ToString("B"), name, version, status, type)
		{
		}

		// Token: 0x06004851 RID: 18513 RVA: 0x00237CE7 File Offset: 0x00235EE7
		internal SPCapability(string id, string name, Version version, SPCapabilityStatus status, SPCapabilityType type)
			: this(id, name, version, status, type, null)
		{
		}

		// Token: 0x06004852 RID: 18514 RVA: 0x00237CF8 File Offset: 0x00235EF8
		internal SPCapability(string id, string name, Version version, SPCapabilityStatus status, SPCapabilityType type, string message)
		{
			this.ID = id;
			this.Name = name;
			this.Version = version;
			this.Status = status;
			this.Type = type;
			if (string.IsNullOrWhiteSpace(message))
			{
				if (type == SPCapabilityType.Feature)
				{
					this.Message = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_AppPrerequisites_FeatureCapabilityGenericMessage", new object[] { name });
				}
				else if (status == SPCapabilityStatus.Disabled)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(2470549U, ULSCat.msoulscat_WSS_AppMarketplace, "message", typeof(ArgumentException));
				}
				else
				{
					this.Message = message;
				}
			}
			else
			{
				this.Message = message;
			}
			this.SubCapabilities = new List<SPCapability>();
		}

		// Token: 0x06004853 RID: 18515 RVA: 0x00237DA4 File Offset: 0x00235FA4
		internal virtual string GetLogMessage()
		{
			StringBuilder stringBuilder = new StringBuilder();
			switch (this.Type)
			{
			case SPCapabilityType.Service:
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Service capability with name='{0}' ", new object[] { this.Name });
				goto IL_0113;
			case SPCapabilityType.Feature:
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Feature capability with ID='{0}', name='{1}', version='{2}' ", new object[] { this.ID, this.Name, this.Version });
				goto IL_0113;
			case SPCapabilityType.AutoProvisioning:
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Deployment capability with name='{0}' ", new object[] { this.Name });
				goto IL_0113;
			case SPCapabilityType.Capability:
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "General capability with name='{0}' ", new object[] { this.Name });
				goto IL_0113;
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Unknown capability with ID='{0}', name='{1}', version='{2}' ", new object[] { this.ID, this.Name, this.Version });
			IL_0113:
			switch (this.Status)
			{
			case SPCapabilityStatus.Disabled:
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "is not enabled.", new object[0]);
				goto IL_01B3;
			case SPCapabilityStatus.Enabled:
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "is enabled.", new object[0]);
				goto IL_01B3;
			case SPCapabilityStatus.UnlicensedForUser:
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "is not licensed for the current user.", new object[0]);
				goto IL_01B3;
			case SPCapabilityStatus.UnlicensedForTenant:
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "is not licensed for the current tenant.", new object[0]);
				goto IL_01B3;
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "is not available.", new object[0]);
			IL_01B3:
			return stringBuilder.ToString();
		}

		// Token: 0x04002D3D RID: 11581
		internal static SPCapability Unknown = new SPCapability(Guid.Empty, string.Empty, null, SPCapabilityStatus.Unavailable);
	}
}
