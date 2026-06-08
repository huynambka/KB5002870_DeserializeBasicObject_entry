using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200306C RID: 12396
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPContentDatabaseTestResult
	{
		// Token: 0x17009A4B RID: 39499
		// (get) Token: 0x0601DFA0 RID: 122784 RVA: 0x00A597F3 File Offset: 0x00A579F3
		// (set) Token: 0x0601DFA1 RID: 122785 RVA: 0x00A597FB File Offset: 0x00A579FB
		public string Category { get; set; }

		// Token: 0x17009A4C RID: 39500
		// (get) Token: 0x0601DFA2 RID: 122786 RVA: 0x00A59804 File Offset: 0x00A57A04
		// (set) Token: 0x0601DFA3 RID: 122787 RVA: 0x00A5980C File Offset: 0x00A57A0C
		public bool Error { get; set; }

		// Token: 0x17009A4D RID: 39501
		// (get) Token: 0x0601DFA4 RID: 122788 RVA: 0x00A59815 File Offset: 0x00A57A15
		// (set) Token: 0x0601DFA5 RID: 122789 RVA: 0x00A5981D File Offset: 0x00A57A1D
		public bool UpgradeBlocking { get; set; }

		// Token: 0x17009A4E RID: 39502
		// (get) Token: 0x0601DFA6 RID: 122790 RVA: 0x00A59826 File Offset: 0x00A57A26
		// (set) Token: 0x0601DFA7 RID: 122791 RVA: 0x00A5982E File Offset: 0x00A57A2E
		public string Message { get; set; }

		// Token: 0x17009A4F RID: 39503
		// (get) Token: 0x0601DFA8 RID: 122792 RVA: 0x00A59837 File Offset: 0x00A57A37
		// (set) Token: 0x0601DFA9 RID: 122793 RVA: 0x00A5983F File Offset: 0x00A57A3F
		public string Remedy { get; set; }

		// Token: 0x17009A50 RID: 39504
		// (get) Token: 0x0601DFAA RID: 122794 RVA: 0x00A59848 File Offset: 0x00A57A48
		// (set) Token: 0x0601DFAB RID: 122795 RVA: 0x00A59850 File Offset: 0x00A57A50
		internal bool Fixed { get; set; }

		// Token: 0x17009A51 RID: 39505
		// (get) Token: 0x0601DFAC RID: 122796 RVA: 0x00A59859 File Offset: 0x00A57A59
		// (set) Token: 0x0601DFAD RID: 122797 RVA: 0x00A59861 File Offset: 0x00A57A61
		internal SPContentDatabaseOrphanRemedyData RemedyData
		{
			get
			{
				return this.m_remedyData;
			}
			set
			{
				this.m_remedyData = value;
			}
		}

		// Token: 0x17009A52 RID: 39506
		// (get) Token: 0x0601DFAE RID: 122798 RVA: 0x00A5986A File Offset: 0x00A57A6A
		public ReadOnlyCollection<SPTestResultLocation> Locations
		{
			get
			{
				if (this.m_locations != null)
				{
					return new ReadOnlyCollection<SPTestResultLocation>(this.m_locations);
				}
				return null;
			}
		}

		// Token: 0x0601DFAF RID: 122799 RVA: 0x00A59881 File Offset: 0x00A57A81
		internal void AddLocation(SPTestResultLocation location)
		{
			if (this.m_locations == null)
			{
				this.m_locations = new List<SPTestResultLocation>();
			}
			this.m_locations.Add(location);
		}

		// Token: 0x0601DFB0 RID: 122800 RVA: 0x00A598A2 File Offset: 0x00A57AA2
		public SPContentDatabaseTestResult(string category, bool error, bool upgradeBlocking, string message, string remedy)
			: this(category, error, upgradeBlocking, message, remedy, null)
		{
		}

		// Token: 0x0601DFB1 RID: 122801 RVA: 0x00A598B2 File Offset: 0x00A57AB2
		public SPContentDatabaseTestResult(string category, bool error, bool upgradeBlocking, string message, string remedy, List<SPTestResultLocation> locations)
		{
			this.Category = category;
			this.Error = error;
			this.UpgradeBlocking = upgradeBlocking;
			this.Message = message;
			this.Remedy = remedy;
			this.m_locations = locations;
		}

		// Token: 0x0401913D RID: 102717
		private SPContentDatabaseOrphanRemedyData m_remedyData;

		// Token: 0x0401913E RID: 102718
		private List<SPTestResultLocation> m_locations = new List<SPTestResultLocation>();
	}
}
