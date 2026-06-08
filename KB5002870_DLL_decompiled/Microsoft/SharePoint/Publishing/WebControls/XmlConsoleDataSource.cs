using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class XmlConsoleDataSource : ConsoleDataSource
{
	private ConsoleNode actionTreeRoot;

	private string configProvider;

	private string errorMessage;

	private bool isBuiltInConfiguration;

	private string ConfigProviderFullPath => SPUtility.GetVersionedGenericSetupPath("Template\\Layouts\\EditingMenu\\", SPUtility.ContextCompatibilityLevel) + configProvider + ".xml";

	public string ConfigurationProvider
	{
		get
		{
			return configProvider;
		}
		set
		{
			configProvider = value;
		}
	}

	public bool IsBuiltInConfiguration
	{
		get
		{
			return isBuiltInConfiguration;
		}
		set
		{
			isBuiltInConfiguration = value;
		}
	}

	public XmlConsoleDataSource()
	{
		actionTreeRoot = null;
		configProvider = null;
		isBuiltInConfiguration = false;
	}

	public override void PopulateDataSource()
	{
		base.PopulateDataSource();
	}

	internal void LoadTreeFromConfigXml()
	{
		ULS.Initialize();
		ULS.SendTraceTag(913274474u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Attempting to load XML from config file \"{0}\".", configProvider);
		try
		{
			actionTreeRoot = ConsoleXmlUtilities.GetConsoleNodeCollectionFromXmlFile(configProvider, isBuiltInConfiguration);
			base.UntrimmedRootNode = actionTreeRoot;
			ULS.SendTraceTag(913274475u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Console XML successfully loaded from {0} on page {1}.", configProvider, CommonUtilities.CurrentUri.AbsoluteUri);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(926442293u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "File Not Found: {0}", ConfigProviderFullPath);
			displayError(ex, new ConsoleError(ex.Message));
		}
		catch (ConsoleXmlFileNotFoundException ex2)
		{
			errorMessage = Resources.GetFormattedString("ErrorConsoleXmlFileNotFound", ex2.FileName);
			ULS.SendTraceTag(926442294u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console file not found: {0}", ex2.FileName);
			displayError(ex2, new ConsoleError(errorMessage));
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(926442295u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "ArgumentException thrown in file {0}: {1}", ConfigProviderFullPath, ex3.Message);
			displayError(ex3, new ConsoleError(ex3.Message));
		}
		catch (XmlSchemaValidationException ex4)
		{
			ULS.SendTraceTag(926442296u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "XML not valid according to schema in file {0}: {1}", ConfigProviderFullPath, ex4.Message);
			displayError(ex4, new ConsoleError(ex4.Message));
		}
		catch (XmlException ex5)
		{
			ULS.SendTraceTag(926442297u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "XML Exception in file {0}: {1}", ConfigProviderFullPath, ex5.Message);
			displayError(ex5, new ConsoleError(ex5.Message));
		}
		catch (ConsoleActionTypeNonexistentException ex6)
		{
			errorMessage = Resources.GetFormattedString("ErrorConsoleActionTypeNonexistent", ex6.FailedType);
			ULS.SendTraceTag(926442337u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console Action Type Nonexistent in file {0}: {1}", ConfigProviderFullPath, ex6.Message);
			displayError(ex6, new ConsoleError(errorMessage));
		}
		catch (ConsoleNodeTypeNonexistentException ex7)
		{
			errorMessage = Resources.GetFormattedString("ErrorConsoleNodeTypeNonexistent", ex7.FailedType);
			ULS.SendTraceTag(926442338u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console Node Type Nonexistent in file {0}: {1}", ConfigProviderFullPath, ex7.Message);
			displayError(ex7, new ConsoleError(errorMessage));
		}
		catch (NullAssemblyReferenceException ex8)
		{
			errorMessage = Resources.GetFormattedString("ErrorNullAssemblyReferenceInConsole", ex8.MissingReference);
			ULS.SendTraceTag(926442339u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Null Assembly Reference in file {0}: {1}", ConfigProviderFullPath, ex8.Message);
			displayError(ex8, new ConsoleError(errorMessage));
		}
		catch (NotConsoleActionException ex9)
		{
			errorMessage = Resources.GetFormattedString("ErrorNotConsoleActionType", ex9.ObjectType);
			ULS.SendTraceTag(926442340u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Specified Type Not a ConsoleAction in file {0}: {1}", ConfigProviderFullPath, ex9.Message);
			displayError(ex9, new ConsoleError(errorMessage));
		}
		catch (NotConsoleNodeException ex10)
		{
			errorMessage = Resources.GetFormattedString("ErrorNotConsoleNodeType", ex10.ObjectType);
			ULS.SendTraceTag(926442341u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Specified Type Not a ConsoleNode in file {0}: {1}", ConfigProviderFullPath, ex10.Message);
			displayError(ex10, new ConsoleError(errorMessage));
		}
		catch (Exception ex11)
		{
			ULS.SendTraceTag(947155765u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Exception in file {0}: {1}", ConfigProviderFullPath, ex11.ToString());
			displayError(ex11, new ConsoleError(ex11.Message));
		}
	}

	private static void displayError(Exception e, ConsoleError myError)
	{
		ConsoleUtilities.ShowError(e, myError);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (Enabled || Visible)
		{
			ULS.SendTraceTag(913274476u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Begin OnLoad of XmlConsoleDataSource from file \"{0}\".", configProvider);
			LoadTreeFromConfigXml();
			base.OnLoad(e);
			ULS.SendTraceTag(913274477u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "End OnLoad of XmlConsoleDataSource from file \"{0}\".", configProvider);
		}
	}
}
