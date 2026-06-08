using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SPContentDeploymentPathPipeBind : SPCmdletPipeBind<ContentDeploymentPath>
{
	private ContentDeploymentPath path;

	private Guid pathId;

	private string pathName;

	public SPContentDeploymentPathPipeBind(ContentDeploymentPath instance)
		: base(instance)
	{
		path = instance;
	}

	public SPContentDeploymentPathPipeBind(string name)
	{
		pathName = name;
	}

	public SPContentDeploymentPathPipeBind(Guid id)
	{
		pathId = id;
	}

	protected override void Discover(ContentDeploymentPath instance)
	{
		if (instance != null)
		{
			pathId = instance.Id;
			pathName = instance.Name;
		}
	}

	public override ContentDeploymentPath Read()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		if (path == null)
		{
			if (!pathId.Equals(Guid.Empty))
			{
				text = pathId.ToString();
				path = ContentDeploymentPath.GetInstance(pathId);
			}
			else if (!string.IsNullOrEmpty(pathName))
			{
				text = pathName;
				path = ContentDeploymentPath.GetInstance(pathName);
			}
		}
		if (path == null)
		{
			throw new SPCmdletPipeBindException(string.Format(CultureInfo.CurrentCulture, Resources.GetString("CmdletParameterPathErrorMessage"), new object[1] { text }));
		}
		return path;
	}
}
