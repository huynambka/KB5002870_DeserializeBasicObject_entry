using System.Globalization;
using System.IO;
using System.Management.Automation;
using System.Threading;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class InstallFormTemplateCmdlet : SPNewCmdletBase<FormTemplate>
{
	private const int MaxInstallWaitTime = 600000;

	private const int InstallSleepInterval = 1000;

	private FormTemplateCollection _xsnCollection;

	private string _path;

	private SwitchParameter _enableGradualUpgrade;

	private SwitchParameter _noWait;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public string Path
	{
		get
		{
			return _path;
		}
		set
		{
			_path = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter EnableGradualUpgrade
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _enableGradualUpgrade;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_enableGradualUpgrade = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter NoWait
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _noWait;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_noWait = value;
		}
	}

	protected override void InternalBeginProcessing()
	{
		_xsnCollection = FormsService.GetLocal().FormTemplates;
	}

	protected override void InternalValidate()
	{
		if (!System.IO.Path.IsPathRooted(Path))
		{
			PathInfo val = ((PSCmdlet)this).CurrentProviderLocation(string.Empty);
			Path = System.IO.Path.Combine(val.Path, Path);
		}
		((SPCmdlet)this).InternalValidate();
	}

	protected override FormTemplate CreateDataObject()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_xsnCollection.UploadFormTemplate(Path);
		}
		catch (DuplicateTemplateException)
		{
			SwitchParameter enableGradualUpgrade = EnableGradualUpgrade;
			if (((SwitchParameter)(ref enableGradualUpgrade)).IsPresent)
			{
				FormTemplateCollection xsnCollection = _xsnCollection;
				string path = Path;
				SwitchParameter enableGradualUpgrade2 = EnableGradualUpgrade;
				xsnCollection.UpgradeFormTemplate(path, (!((SwitchParameter)(ref enableGradualUpgrade2)).IsPresent) ? FormTemplateCollection.UpgradeType.Overwrite : FormTemplateCollection.UpgradeType.Gradual);
			}
			else
			{
				if (!PromptForOverwrite())
				{
					return null;
				}
				_xsnCollection.UpgradeFormTemplate(Path, FormTemplateCollection.UpgradeType.Gradual);
			}
		}
		FormTemplate formTemplate = _xsnCollection.ItemFromFile(Path);
		SwitchParameter noWait = NoWait;
		if (!((SwitchParameter)(ref noWait)).IsPresent)
		{
			int num = 0;
			while (num * 1000 < 600000)
			{
				try
				{
					formTemplate.ValidateStateForActivation();
				}
				catch (InfoPathLocalizedException)
				{
					ReportWorking(num % 4);
					Thread.Sleep(1000);
					num++;
					continue;
				}
				break;
			}
		}
		return formTemplate;
	}

	private void ReportWorking(int numDots)
	{
		string text = "....";
		((SPCmdlet)this).WriteProgress(string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InstallFormTemplateActivity), new object[1] { FilePathUtils.GetFileNameFromUriNoEncoding(Path) }), InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InstallFormTemplateStatus) + text.Substring(0, numDots), 0);
	}

	private bool PromptForOverwrite()
	{
		return ((Cmdlet)this).ShouldProcess(string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormTemplateAlreadyExists), new object[1] { FilePathUtils.GetFileNameFromUriNoEncoding(Path) }));
	}

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}
}
