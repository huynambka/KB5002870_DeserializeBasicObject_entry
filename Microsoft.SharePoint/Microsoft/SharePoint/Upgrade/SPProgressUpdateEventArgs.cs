using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200304F RID: 12367
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProgressUpdateEventArgs : EventArgs
	{
		// Token: 0x0601DEC7 RID: 122567 RVA: 0x00A52CC1 File Offset: 0x00A50EC1
		public SPProgressUpdateEventArgs(string feature, double percentage)
		{
			if (feature == null)
			{
				throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "feature", new object[0]));
			}
			this.m_feature = feature;
			this.m_percentage = percentage;
		}

		// Token: 0x0601DEC8 RID: 122568 RVA: 0x00A52CF8 File Offset: 0x00A50EF8
		public SPProgressUpdateEventArgs(string feature, uint numSteps, uint currentStep)
		{
			if (feature == null)
			{
				throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "feature", new object[0]));
			}
			if (currentStep > numSteps)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The current step cannot be greater than the total number of steps", new object[0]), string.Format(CultureInfo.InvariantCulture, "currentStep", new object[0]));
			}
			this.m_feature = feature;
			this.m_numSteps = numSteps;
			this.m_currStep = currentStep;
		}

		// Token: 0x170099EA RID: 39402
		// (get) Token: 0x0601DEC9 RID: 122569 RVA: 0x00A52D72 File Offset: 0x00A50F72
		internal string Feature
		{
			get
			{
				return this.m_feature;
			}
		}

		// Token: 0x170099EB RID: 39403
		// (get) Token: 0x0601DECA RID: 122570 RVA: 0x00A52D7A File Offset: 0x00A50F7A
		internal uint TotalSteps
		{
			get
			{
				return this.m_numSteps;
			}
		}

		// Token: 0x170099EC RID: 39404
		// (get) Token: 0x0601DECB RID: 122571 RVA: 0x00A52D82 File Offset: 0x00A50F82
		internal uint CurrentStep
		{
			get
			{
				return this.m_currStep;
			}
		}

		// Token: 0x170099ED RID: 39405
		// (get) Token: 0x0601DECC RID: 122572 RVA: 0x00A52D8A File Offset: 0x00A50F8A
		internal double Percentage
		{
			get
			{
				return this.m_percentage;
			}
		}

		// Token: 0x0401905D RID: 102493
		private string m_feature;

		// Token: 0x0401905E RID: 102494
		private uint m_numSteps;

		// Token: 0x0401905F RID: 102495
		private uint m_currStep;

		// Token: 0x04019060 RID: 102496
		private double m_percentage;
	}
}
