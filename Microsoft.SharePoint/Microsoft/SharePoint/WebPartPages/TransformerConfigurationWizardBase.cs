using System;
using System.ComponentModel;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F1E RID: 12062
	internal abstract class TransformerConfigurationWizardBase : Wizard, ITransformerConfigurationControl
	{
		// Token: 0x170096B7 RID: 38583
		// (get) Token: 0x0601D2AA RID: 119466
		protected abstract PropertyDescriptorCollection ConsumerSchema { get; }

		// Token: 0x170096B8 RID: 38584
		// (get) Token: 0x0601D2AB RID: 119467 RVA: 0x009FA420 File Offset: 0x009F8620
		// (set) Token: 0x0601D2AC RID: 119468 RVA: 0x009FA428 File Offset: 0x009F8628
		protected string[] OldConsumerNames
		{
			get
			{
				return this._oldConsumerNames;
			}
			set
			{
				this._oldConsumerNames = value;
			}
		}

		// Token: 0x170096B9 RID: 38585
		// (get) Token: 0x0601D2AD RID: 119469 RVA: 0x009FA431 File Offset: 0x009F8631
		// (set) Token: 0x0601D2AE RID: 119470 RVA: 0x009FA439 File Offset: 0x009F8639
		protected string[] OldProviderNames
		{
			get
			{
				return this._oldProviderNames;
			}
			set
			{
				this._oldProviderNames = value;
			}
		}

		// Token: 0x170096BA RID: 38586
		// (get) Token: 0x0601D2AF RID: 119471
		protected abstract PropertyDescriptorCollection ProviderSchema { get; }

		// Token: 0x140000D1 RID: 209
		// (add) Token: 0x0601D2B0 RID: 119472 RVA: 0x009FA442 File Offset: 0x009F8642
		// (remove) Token: 0x0601D2B1 RID: 119473 RVA: 0x009FA455 File Offset: 0x009F8655
		public event EventHandler Cancelled
		{
			add
			{
				base.Events.AddHandler(TransformerConfigurationWizardBase.EventCancelled, value);
			}
			remove
			{
				base.Events.RemoveHandler(TransformerConfigurationWizardBase.EventCancelled, value);
			}
		}

		// Token: 0x140000D2 RID: 210
		// (add) Token: 0x0601D2B2 RID: 119474 RVA: 0x009FA468 File Offset: 0x009F8668
		// (remove) Token: 0x0601D2B3 RID: 119475 RVA: 0x009FA47B File Offset: 0x009F867B
		public event EventHandler Succeeded
		{
			add
			{
				base.Events.AddHandler(TransformerConfigurationWizardBase.EventSucceeded, value);
			}
			remove
			{
				base.Events.RemoveHandler(TransformerConfigurationWizardBase.EventSucceeded, value);
			}
		}

		// Token: 0x0601D2B4 RID: 119476
		protected abstract void CreateWizardSteps();

		// Token: 0x0601D2B5 RID: 119477 RVA: 0x009FA490 File Offset: 0x009F8690
		protected override void LoadControlState(object savedState)
		{
			if (savedState == null)
			{
				this.CreateWizardSteps();
				base.LoadControlState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 3)
			{
				throw new ArgumentException(WebPartPageResource.GetString("InvalidControlState"));
			}
			if (array[1] != null)
			{
				this.OldProviderNames = (string[])array[1];
			}
			if (array[2] != null)
			{
				this.OldConsumerNames = (string[])array[2];
			}
			this.CreateWizardSteps();
			base.LoadControlState(array[0]);
		}

		// Token: 0x0601D2B6 RID: 119478 RVA: 0x009FA500 File Offset: 0x009F8700
		protected override void OnCancelButtonClick(EventArgs e)
		{
			this.OnCancelled(EventArgs.Empty);
			base.OnCancelButtonClick(e);
		}

		// Token: 0x0601D2B7 RID: 119479 RVA: 0x009FA514 File Offset: 0x009F8714
		private void OnCancelled(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TransformerConfigurationWizardBase.EventCancelled];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0601D2B8 RID: 119480 RVA: 0x009FA542 File Offset: 0x009F8742
		protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
		{
			this.OnSucceeded(EventArgs.Empty);
			base.OnFinishButtonClick(e);
		}

		// Token: 0x0601D2B9 RID: 119481 RVA: 0x009FA558 File Offset: 0x009F8758
		protected override void OnInit(EventArgs e)
		{
			this.DisplayCancelButton = true;
			this.DisplaySideBar = false;
			this.CancelButtonText = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConnectionsCancel"));
			this.FinishCompleteButtonText = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConnectionsFinish"));
			if (this.Page != null)
			{
				this.Page.RegisterRequiresControlState(this);
				this.Page.PreRenderComplete += this.OnPagePreRenderComplete;
			}
			base.OnInit(e);
		}

		// Token: 0x0601D2BA RID: 119482 RVA: 0x009FA5D0 File Offset: 0x009F87D0
		private void OnPagePreRenderComplete(object sender, EventArgs e)
		{
			string[] array = this.ConvertSchemaToArray(this.ProviderSchema);
			string[] array2 = this.ConvertSchemaToArray(this.ConsumerSchema);
			if (this.StringArraysDifferent(array, this.OldProviderNames) || this.StringArraysDifferent(array2, this.OldConsumerNames) || this.WizardSteps.Count == 0)
			{
				this.OldProviderNames = array;
				this.OldConsumerNames = array2;
				this.WizardSteps.Clear();
				base.ClearChildState();
				this.CreateWizardSteps();
				this.ActiveStepIndex = 0;
			}
		}

		// Token: 0x0601D2BB RID: 119483 RVA: 0x009FA650 File Offset: 0x009F8850
		private string[] ConvertSchemaToArray(PropertyDescriptorCollection schema)
		{
			string[] array = null;
			if (schema != null && schema.Count > 0)
			{
				array = new string[schema.Count * 2];
				for (int i = 0; i < schema.Count; i++)
				{
					PropertyDescriptor propertyDescriptor = schema[i];
					if (propertyDescriptor != null)
					{
						array[2 * i] = propertyDescriptor.DisplayName;
						array[2 * i + 1] = propertyDescriptor.Name;
					}
				}
			}
			return array;
		}

		// Token: 0x0601D2BC RID: 119484 RVA: 0x009FA6B0 File Offset: 0x009F88B0
		private void OnSucceeded(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TransformerConfigurationWizardBase.EventSucceeded];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0601D2BD RID: 119485 RVA: 0x009FA6E0 File Offset: 0x009F88E0
		protected override object SaveControlState()
		{
			object[] array = new object[]
			{
				base.SaveControlState(),
				this.OldProviderNames,
				this.OldConsumerNames
			};
			for (int i = 0; i < 3; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x0601D2BE RID: 119486 RVA: 0x009FA724 File Offset: 0x009F8924
		private bool StringArraysDifferent(string[] arrA, string[] arrB)
		{
			int num = ((arrA == null) ? 0 : arrA.Length);
			int num2 = ((arrB == null) ? 0 : arrB.Length);
			if (num != num2)
			{
				return true;
			}
			for (int i = 0; i < num2; i++)
			{
				if (arrA[i] != arrB[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040187D7 RID: 100311
		private const int baseIndex = 0;

		// Token: 0x040187D8 RID: 100312
		private const int oldProviderNamesIndex = 1;

		// Token: 0x040187D9 RID: 100313
		private const int oldConsumerNamesIndex = 2;

		// Token: 0x040187DA RID: 100314
		private const int controlStateArrayLength = 3;

		// Token: 0x040187DB RID: 100315
		private string[] _oldProviderNames;

		// Token: 0x040187DC RID: 100316
		private string[] _oldConsumerNames;

		// Token: 0x040187DD RID: 100317
		private static readonly object EventCancelled = new object();

		// Token: 0x040187DE RID: 100318
		private static readonly object EventSucceeded = new object();
	}
}
