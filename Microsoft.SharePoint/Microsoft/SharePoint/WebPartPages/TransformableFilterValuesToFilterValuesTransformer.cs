using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FF9 RID: 12281
	[WebPartTransformer(typeof(ITransformableFilterValues), typeof(IFilterValues))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class TransformableFilterValuesToFilterValuesTransformer : WebPartTransformer, IFilterValues
	{
		// Token: 0x170098F5 RID: 39157
		// (get) Token: 0x0601DBE8 RID: 121832 RVA: 0x00A47290 File Offset: 0x00A45490
		// (set) Token: 0x0601DBE9 RID: 121833 RVA: 0x00A47298 File Offset: 0x00A45498
		public string MappedConsumerParameterName
		{
			get
			{
				return this.mappedParameterName;
			}
			set
			{
				this.mappedParameterName = value;
			}
		}

		// Token: 0x170098F6 RID: 39158
		// (get) Token: 0x0601DBEA RID: 121834 RVA: 0x00A472A4 File Offset: 0x00A454A4
		private ConsumerParameter MappedParameter
		{
			get
			{
				if (this.mappedParameter == null && !string.IsNullOrEmpty(this.mappedParameterName) && this.consumerParameters != null)
				{
					foreach (ConsumerParameter consumerParameter in this.consumerParameters)
					{
						if (string.Compare(consumerParameter.Name, this.mappedParameterName, StringComparison.InvariantCulture) == 0)
						{
							this.mappedParameter = consumerParameter;
							break;
						}
					}
				}
				return this.mappedParameter;
			}
		}

		// Token: 0x170098F7 RID: 39159
		// (get) Token: 0x0601DBEB RID: 121835 RVA: 0x00A4732C File Offset: 0x00A4552C
		string IFilterValues.ParameterName
		{
			get
			{
				ConsumerParameter consumerParameter = this.MappedParameter;
				string text;
				if (consumerParameter != null)
				{
					text = consumerParameter.Name;
				}
				else
				{
					text = this.providerFilter.ParameterName;
				}
				return text;
			}
		}

		// Token: 0x170098F8 RID: 39160
		// (get) Token: 0x0601DBEC RID: 121836 RVA: 0x00A4735C File Offset: 0x00A4555C
		ReadOnlyCollection<string> IFilterValues.ParameterValues
		{
			get
			{
				ReadOnlyCollection<string> readOnlyCollection = null;
				if (this.providerFilter != null)
				{
					readOnlyCollection = this.providerFilter.ParameterValues;
				}
				return readOnlyCollection;
			}
		}

		// Token: 0x170098F9 RID: 39161
		// (get) Token: 0x0601DBED RID: 121837 RVA: 0x00A47380 File Offset: 0x00A45580
		private ReadOnlyCollection<ConsumerParameter> ConsumerParameters
		{
			get
			{
				if (this.consumerParameters != null)
				{
					return this.consumerParameters;
				}
				return new ReadOnlyCollection<ConsumerParameter>(new ConsumerParameter[0]);
			}
		}

		// Token: 0x170098FA RID: 39162
		// (get) Token: 0x0601DBEE RID: 121838 RVA: 0x00A4739C File Offset: 0x00A4559C
		private string ProviderParameterName
		{
			get
			{
				return this.providerFilter.ParameterName;
			}
		}

		// Token: 0x0601DBEF RID: 121839 RVA: 0x00A473A9 File Offset: 0x00A455A9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override Control CreateConfigurationControl()
		{
			return new TransformableFilterValuesToFilterValuesTransformer.FilterToFilterConfigurationWizard(this);
		}

		// Token: 0x0601DBF0 RID: 121840 RVA: 0x00A473B1 File Offset: 0x00A455B1
		void IFilterValues.SetConsumerParameters(ReadOnlyCollection<ConsumerParameter> parameters)
		{
			this.consumerParameters = parameters;
		}

		// Token: 0x0601DBF1 RID: 121841 RVA: 0x00A473BA File Offset: 0x00A455BA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override object Transform(object providerData)
		{
			this.providerFilter = (ITransformableFilterValues)providerData;
			return this;
		}

		// Token: 0x0601DBF2 RID: 121842 RVA: 0x00A473C9 File Offset: 0x00A455C9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadConfigurationState(object savedState)
		{
			this.mappedParameterName = (string)savedState;
		}

		// Token: 0x0601DBF3 RID: 121843 RVA: 0x00A473D7 File Offset: 0x00A455D7
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SaveConfigurationState()
		{
			return this.mappedParameterName;
		}

		// Token: 0x0601DBF4 RID: 121844 RVA: 0x00A473E0 File Offset: 0x00A455E0
		internal static PropertyDescriptorCollection ConsumerParametersToPropDescCollection(ICollection<ConsumerParameter> parameters)
		{
			int num = ((parameters == null) ? 0 : parameters.Count);
			PropertyDescriptor[] array = new PropertyDescriptor[num];
			int num2 = 0;
			foreach (ConsumerParameter consumerParameter in parameters)
			{
				array[num2++] = TypeDescriptor.CreateProperty(typeof(TransformableFilterValuesToFilterValuesTransformer), consumerParameter.Name, typeof(string), null);
			}
			return new PropertyDescriptorCollection(array);
		}

		// Token: 0x04018EC6 RID: 102086
		private ReadOnlyCollection<ConsumerParameter> consumerParameters;

		// Token: 0x04018EC7 RID: 102087
		private string mappedParameterName;

		// Token: 0x04018EC8 RID: 102088
		private ConsumerParameter mappedParameter;

		// Token: 0x04018EC9 RID: 102089
		private ITransformableFilterValues providerFilter;

		// Token: 0x02002FFA RID: 12282
		private sealed class FilterToFilterConfigurationWizard : TransformerConfigurationWizardBase
		{
			// Token: 0x0601DBF6 RID: 121846 RVA: 0x00A47474 File Offset: 0x00A45674
			public FilterToFilterConfigurationWizard(TransformableFilterValuesToFilterValuesTransformer owner)
			{
				this._owner = owner;
			}

			// Token: 0x170098FB RID: 39163
			// (get) Token: 0x0601DBF7 RID: 121847 RVA: 0x00A47490 File Offset: 0x00A45690
			protected override PropertyDescriptorCollection ConsumerSchema
			{
				get
				{
					List<ConsumerParameter> list = new List<ConsumerParameter>();
					foreach (ConsumerParameter consumerParameter in this._owner.ConsumerParameters)
					{
						ConsumerParameterCapabilities capabilities = consumerParameter.Capabilities;
						bool flag = (capabilities & ConsumerParameterCapabilities.SupportsAllValue) == ConsumerParameterCapabilities.SupportsAllValue;
						bool flag2 = (capabilities & ConsumerParameterCapabilities.SupportsEmptyValue) == ConsumerParameterCapabilities.SupportsEmptyValue;
						bool flag3 = (capabilities & ConsumerParameterCapabilities.SupportsMultipleValues) == ConsumerParameterCapabilities.SupportsMultipleValues;
						ITransformableFilterValues providerFilter = this._owner.providerFilter;
						bool flag4 = true;
						if ((providerFilter.AllowAllValue && !flag) || (providerFilter.AllowEmptyValue && !flag2) || (providerFilter.AllowMultipleValues && !flag3))
						{
							flag4 = false;
						}
						if (flag4)
						{
							list.Add(consumerParameter);
						}
					}
					return TransformableFilterValuesToFilterValuesTransformer.ConsumerParametersToPropDescCollection(list);
				}
			}

			// Token: 0x170098FC RID: 39164
			// (get) Token: 0x0601DBF8 RID: 121848 RVA: 0x00A47550 File Offset: 0x00A45750
			protected override PropertyDescriptorCollection ProviderSchema
			{
				get
				{
					return new PropertyDescriptorCollection(new PropertyDescriptor[] { TypeDescriptor.CreateProperty(base.GetType(), this._owner.ProviderParameterName, typeof(string), null) });
				}
			}

			// Token: 0x0601DBF9 RID: 121849 RVA: 0x00A47590 File Offset: 0x00A45790
			protected override void CreateWizardSteps()
			{
				int num = ((base.OldProviderNames != null) ? base.OldProviderNames.Length : 0);
				if (num > 0)
				{
					ListItem[] array = null;
					int num2 = ((base.OldConsumerNames != null) ? base.OldConsumerNames.Length : 0);
					if (num2 > 0)
					{
						array = new ListItem[num2 / 2];
						for (int i = 0; i < num2 / 2; i++)
						{
							array[i] = new ListItem(base.OldConsumerNames[2 * i], base.OldConsumerNames[2 * i + 1]);
						}
					}
					int num3 = 0;
					WizardStep wizardStep = new WizardStep();
					wizardStep.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SourceParamNameLiteral"))));
					Label label = new Label();
					label.Text = SPHttpUtility.HtmlEncode(base.OldProviderNames[2 * num3]);
					label.Font.Bold = true;
					wizardStep.Controls.Add(label);
					wizardStep.Controls.Add(new LiteralControl(this.constBr));
					wizardStep.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TargetParamNameLiteral"))));
					this.parameterNames = new DropDownList();
					this.parameterNames.ID = "MappedConsumerParameterName" + num3;
					if (array != null)
					{
						foreach (ListItem listItem in array)
						{
							this.parameterNames.Items.Add(new ListItem(listItem.Text, listItem.Value));
						}
						string mappedConsumerParameterName = this._owner.MappedConsumerParameterName;
						if (!string.IsNullOrEmpty(mappedConsumerParameterName))
						{
							this.parameterNames.SelectedValue = mappedConsumerParameterName;
						}
					}
					else
					{
						this.parameterNames.Items.Add(new ListItem(WebPartPageResource.GetString("NoParameters")));
						this.parameterNames.Enabled = false;
					}
					wizardStep.Controls.Add(this.parameterNames);
					this.WizardSteps.Add(wizardStep);
					return;
				}
				WizardStep wizardStep2 = new WizardStep();
				wizardStep2.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NoParameters"))));
				this.WizardSteps.Add(wizardStep2);
			}

			// Token: 0x0601DBFA RID: 121850 RVA: 0x00A477AF File Offset: 0x00A459AF
			protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
			{
				if (this.parameterNames.Enabled)
				{
					this._owner.MappedConsumerParameterName = this.parameterNames.SelectedValue;
					base.OnFinishButtonClick(e);
					return;
				}
				base.OnCancelButtonClick(e);
			}

			// Token: 0x04018ECA RID: 102090
			private const string consumerFieldNameID = "MappedConsumerParameterName";

			// Token: 0x04018ECB RID: 102091
			private DropDownList parameterNames;

			// Token: 0x04018ECC RID: 102092
			private TransformableFilterValuesToFilterValuesTransformer _owner;

			// Token: 0x04018ECD RID: 102093
			private readonly string constBr = "<br />";
		}
	}
}
