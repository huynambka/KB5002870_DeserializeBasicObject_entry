using System;
using System.ComponentModel;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class TransformerConfigurationWizardBase : Wizard, ITransformerConfigurationControl
{
	private const int baseIndex = 0;

	private const int oldProviderNamesIndex = 1;

	private const int oldConsumerNamesIndex = 2;

	private const int controlStateArrayLength = 3;

	private string[] _oldProviderNames;

	private string[] _oldConsumerNames;

	private static readonly object EventCancelled = new object();

	private static readonly object EventSucceeded = new object();

	protected abstract PropertyDescriptorCollection ConsumerSchema { get; }

	protected string[] OldConsumerNames
	{
		get
		{
			return _oldConsumerNames;
		}
		set
		{
			_oldConsumerNames = value;
		}
	}

	protected string[] OldProviderNames
	{
		get
		{
			return _oldProviderNames;
		}
		set
		{
			_oldProviderNames = value;
		}
	}

	protected abstract PropertyDescriptorCollection ProviderSchema { get; }

	public event EventHandler Cancelled
	{
		add
		{
			base.Events.AddHandler(EventCancelled, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventCancelled, value);
		}
	}

	public event EventHandler Succeeded
	{
		add
		{
			base.Events.AddHandler(EventSucceeded, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventSucceeded, value);
		}
	}

	protected abstract void CreateWizardSteps();

	protected override void LoadControlState(object savedState)
	{
		if (savedState == null)
		{
			CreateWizardSteps();
			base.LoadControlState((object)null);
			return;
		}
		object[] array = (object[])savedState;
		if (array.Length != 3)
		{
			throw new ArgumentException(WebPartPageResource.GetString("InvalidControlState"));
		}
		if (array[1] != null)
		{
			OldProviderNames = (string[])array[1];
		}
		if (array[2] != null)
		{
			OldConsumerNames = (string[])array[2];
		}
		CreateWizardSteps();
		base.LoadControlState(array[0]);
	}

	protected override void OnCancelButtonClick(EventArgs e)
	{
		OnCancelled(EventArgs.Empty);
		base.OnCancelButtonClick(e);
	}

	private void OnCancelled(EventArgs e)
	{
		((EventHandler)base.Events[EventCancelled])?.Invoke(this, e);
	}

	protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
	{
		OnSucceeded(EventArgs.Empty);
		base.OnFinishButtonClick(e);
	}

	protected override void OnInit(EventArgs e)
	{
		DisplayCancelButton = true;
		DisplaySideBar = false;
		CancelButtonText = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConnectionsCancel"));
		FinishCompleteButtonText = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConnectionsFinish"));
		if (Page != null)
		{
			Page.RegisterRequiresControlState(this);
			Page.PreRenderComplete += OnPagePreRenderComplete;
		}
		base.OnInit(e);
	}

	private void OnPagePreRenderComplete(object sender, EventArgs e)
	{
		string[] array = ConvertSchemaToArray(ProviderSchema);
		string[] array2 = ConvertSchemaToArray(ConsumerSchema);
		if (StringArraysDifferent(array, OldProviderNames) || StringArraysDifferent(array2, OldConsumerNames) || WizardSteps.Count == 0)
		{
			OldProviderNames = array;
			OldConsumerNames = array2;
			WizardSteps.Clear();
			ClearChildState();
			CreateWizardSteps();
			ActiveStepIndex = 0;
		}
	}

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

	private void OnSucceeded(EventArgs e)
	{
		((EventHandler)base.Events[EventSucceeded])?.Invoke(this, e);
	}

	protected override object SaveControlState()
	{
		object[] array = new object[3]
		{
			base.SaveControlState(),
			OldProviderNames,
			OldConsumerNames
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

	private bool StringArraysDifferent(string[] arrA, string[] arrB)
	{
		int num = ((arrA != null) ? arrA.Length : 0);
		int num2 = ((arrB != null) ? arrB.Length : 0);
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
}
