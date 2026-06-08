using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Install", "SPDataConnectionFile", SupportsShouldProcess = true)]
internal sealed class InstallDataConnectionFileCmdlet : SPNewCmdletBase<DataConnectionFile>
{
	private DataConnectionFileCollection _udcCollection;

	private string _path;

	private string _category;

	private SwitchParameter _webAccessible;

	private SwitchParameter _overwrite;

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
	[ValidateLength(0, 255)]
	public string Category
	{
		get
		{
			return _category;
		}
		set
		{
			_category = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipelineByPropertyName = true)]
	public SwitchParameter WebAccessible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _webAccessible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_webAccessible = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter Overwrite
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _overwrite;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_overwrite = value;
		}
	}

	protected override void InternalBeginProcessing()
	{
		_udcCollection = FormsService.GetLocal().DataConnectionFiles;
	}

	internal bool PromptForOverwrite()
	{
		return ((Cmdlet)this).ShouldProcess(string.Format(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileAlreadyExists), FilePathUtils.GetFileNameFromUriNoEncoding(Path)));
	}

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override DataConnectionFile CreateDataObject()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DataConnectionFileCollection udcCollection = _udcCollection;
			string path = Path;
			SwitchParameter webAccessible = WebAccessible;
			bool isPresent = ((SwitchParameter)(ref webAccessible)).IsPresent;
			SwitchParameter overwrite = Overwrite;
			udcCollection.Add(path, isPresent, ((SwitchParameter)(ref overwrite)).IsPresent, (Category != null) ? Category : string.Empty);
		}
		catch (InfoPathLocalizedException ex)
		{
			SwitchParameter overwrite2 = Overwrite;
			if (((SwitchParameter)(ref overwrite2)).IsPresent || !(ex.Message == InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileOverwriteFailure)))
			{
				throw;
			}
			if (PromptForOverwrite())
			{
				DataConnectionFileCollection udcCollection2 = _udcCollection;
				string path2 = Path;
				SwitchParameter webAccessible2 = WebAccessible;
				udcCollection2.Add(path2, ((SwitchParameter)(ref webAccessible2)).IsPresent, overwrite: true, (Category != null) ? Category : string.Empty);
			}
		}
		return ((SPPersistedObjectCollection<DataConnectionFile>)(object)_udcCollection).GetValue<DataConnectionFile>(FilePathUtils.GetFileNameFromUriNoEncoding(Path));
	}
}
