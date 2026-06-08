using System;
using System.Collections.Generic;
using System.Text;
using System.Workflow.ComponentModel;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024A9 RID: 9385
	internal class ActivityDetailsSerializationManager
	{
		// Token: 0x06016EFB RID: 93947 RVA: 0x008BF5AB File Offset: 0x008BD7AB
		internal ActivityDetailsSerializationManager()
			: this(new ActivityDetailsCSVProvider())
		{
		}

		// Token: 0x06016EFC RID: 93948 RVA: 0x008BF5B8 File Offset: 0x008BD7B8
		internal ActivityDetailsSerializationManager(ActivityDetailsSerializationProvider provider)
		{
			this._detailsByName = new Dictionary<string, string>();
			this._serializationProvider = provider;
		}

		// Token: 0x17006DC2 RID: 28098
		// (get) Token: 0x06016EFD RID: 93949 RVA: 0x008BF5D2 File Offset: 0x008BD7D2
		internal Dictionary<string, string> DetailsByName
		{
			get
			{
				return this._detailsByName;
			}
		}

		// Token: 0x17006DC3 RID: 28099
		// (get) Token: 0x06016EFE RID: 93950 RVA: 0x008BF5DA File Offset: 0x008BD7DA
		internal ActivityDetailsSerializationProvider SerializationProvider
		{
			get
			{
				return this._serializationProvider;
			}
		}

		// Token: 0x06016EFF RID: 93951 RVA: 0x008BF5E4 File Offset: 0x008BD7E4
		internal string GetActivityDetails(Activity activity)
		{
			if (activity == null)
			{
				return null;
			}
			string text = string.Empty;
			string text2;
			try
			{
				text = this.GetActivityDetailsForActivity(activity);
				CompositeActivity compositeActivity = activity as CompositeActivity;
				if (compositeActivity == null)
				{
					text2 = text;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder(text);
					foreach (Activity activity2 in compositeActivity.Activities)
					{
						stringBuilder.Append(ActivityDetailsSerializationManager.ACTIVITY_DETAILS_DELIMITER).Append(this.GetActivityDetails(activity2));
					}
					text2 = stringBuilder.ToString();
				}
			}
			catch (Exception)
			{
				text2 = string.Empty;
			}
			return text2;
		}

		// Token: 0x06016F00 RID: 93952 RVA: 0x008BF694 File Offset: 0x008BD894
		internal string GetActivityDetailsForActivity(Activity activity)
		{
			string text = this.SerializationProvider.SerializeActivityDetails(activity);
			this.DetailsByName[activity.Name] = text;
			return text;
		}

		// Token: 0x0400EEC1 RID: 61121
		private Dictionary<string, string> _detailsByName;

		// Token: 0x0400EEC2 RID: 61122
		private ActivityDetailsSerializationProvider _serializationProvider;

		// Token: 0x0400EEC3 RID: 61123
		internal static string ACTIVITY_DETAILS_DELIMITER = "\n";

		// Token: 0x0400EEC4 RID: 61124
		internal static string VISIO_SHAPEGUID = "ShapeGuid";
	}
}
