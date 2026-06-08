using System;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

public sealed class ApplicationHost : Application
{
	private static EnvironmentHost _environment;

	private UserHost _user;

	public override string Name => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ApplicationName);

	public override WindowCollection Windows
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override XmlFormCollection XmlForms
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override Window ActiveWindow
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string Version
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override object LanguageSettings
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override MachineState MachineOnlineState
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override Environment Environment => (Environment)(object)_environment;

	public override User User
	{
		get
		{
			if (_user == null)
			{
				_user = new UserHost();
			}
			return (User)(object)_user;
		}
	}

	public override int UsableWidth
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override int UsableHeight
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override object ComAddIns
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	static ApplicationHost()
	{
		AppDomain.CurrentDomain.SetData("ServerApplication", new ApplicationHost());
		_environment = new EnvironmentHost();
	}

	internal static void EnsureApplication()
	{
	}

	public override void Quit()
	{
		throw new NotImplementedException();
	}

	public override void Quit(bool force)
	{
		throw new NotImplementedException();
	}

	public override void RegisterFormTemplate(string formTemplateLocation)
	{
		throw new NotImplementedException();
	}

	public override void RegisterFormTemplate(string formTemplateLocation, string behavior)
	{
		throw new NotImplementedException();
	}

	public override void UnregisterFormTemplate(string formTemplateLocation)
	{
		throw new NotImplementedException();
	}

	public override void CacheFormTemplate(string formTemplateLocation)
	{
		throw new NotImplementedException();
	}

	public override bool IsDestinationReachable(string destination)
	{
		throw new NotImplementedException();
	}

	public override string GetFormTemplateLocation(string cacheId)
	{
		throw new NotImplementedException();
	}
}
