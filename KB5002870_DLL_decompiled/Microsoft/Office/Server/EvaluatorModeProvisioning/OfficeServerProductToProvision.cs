using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.EvaluatorModeProvisioning;

internal sealed class OfficeServerProductToProvision
{
	internal const string SearchServerProvisionerName = "SearchServerProvisioner";

	internal const string OfficeServerProvisionerName = "OfficeServerProvisioner";

	internal const string ProjectServerProvisionerName = "ProjectServerProvisioner";

	internal const string InfoPathFormsServerProvisionerName = "InfoPathFormsServerProvisionerName";

	internal const string WacServerProvisionerName = "WacServerProvisionerName";

	internal const string WSSProvisionerName = "SharePointProvisioner";

	internal static OfficeServerProductToProvision ProjectServer = new OfficeServerProductToProvision("110F", "ProjectServerProvisioner", "Microsoft.Office.Project.Server.Administration", "Microsoft.Office.Project.Server.Administration.EvaluatorModeProvisioning");

	internal static OfficeServerProductToProvision OfficeServer = new OfficeServerProductToProvision("1167", "OfficeServerProvisioner");

	internal static OfficeServerProductToProvision InfoPathFormsServer = new OfficeServerProductToProvision("1111", "InfoPathFormsServerProvisionerName");

	internal static OfficeServerProductToProvision SearchServer = new OfficeServerProductToProvision("111C", "SearchServerProvisioner", "Microsoft.Office.Server.Search", "Microsoft.Office.Server.Search.Administration.SearchServerWizardProvisioner");

	internal static OfficeServerProductToProvision WacServer = new OfficeServerProductToProvision("112D", "WacServerProvisionerName");

	internal static OfficeServerProductToProvision WSSServer = new OfficeServerProductToProvision("1110", "SharePointProvisioner");

	private string productId;

	private string provisionTypeName;

	private string provisionerName;

	internal string ProductId => productId;

	internal string ProvisionTypeName => provisionTypeName;

	public OfficeServerProductToProvision(string id, string name)
	{
		Tracer.Enter("OfficeServerProductToProvision.OfficeServerProductToProvision");
		if (string.IsNullOrEmpty(id))
		{
			throw new ArgumentNullException("id");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		provisionerName = name;
		productId = id;
		Tracer.Leave("OfficeServerProductToProvision.OfficeServerProductToProvision");
	}

	public OfficeServerProductToProvision(string id, string name, string provisioningAssemblyWithoutExtention, string fullyQualifiedProvisioningClass)
	{
		Tracer.Enter("OfficeServerProductToProvision.OfficeServerProductToProvision");
		if (string.IsNullOrEmpty(id))
		{
			throw new ArgumentNullException("id");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrEmpty(provisioningAssemblyWithoutExtention))
		{
			throw new ArgumentNullException("provisioningAssemblyWithoutExtention");
		}
		if (string.IsNullOrEmpty(fullyQualifiedProvisioningClass))
		{
			throw new ArgumentNullException("fullyQualifiedProvisioningClass");
		}
		AssemblyName name2 = Assembly.GetExecutingAssembly().GetName();
		provisionerName = name;
		productId = id;
		string newValue = string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[2] { fullyQualifiedProvisioningClass, provisioningAssemblyWithoutExtention });
		provisionTypeName = name2.FullName.Replace(name2.Name, newValue);
		Tracer.Leave("OfficeServerProductToProvision.OfficeServerProductToProvision");
	}

	internal bool IsEqual(Guid productGuid)
	{
		Tracer.Enter("OfficeServerProductToProvision.IsEqual");
		Tracer.TraceLogInfo("Trying to see if product id {0} is equal to the product id in guid {1}", productId, productGuid);
		string text = productGuid.ToString();
		Tracer.TraceLogInfo("We are tying to see if guid {0} is an office server guid with a product id of {1}", text, productId);
		string text2 = text.Substring(2, 2);
		Tracer.TraceLogInfo("Major version for the guid is {0}", text2);
		string text3 = text.Substring(24, 12);
		Tracer.TraceLogInfo("office family id for the guid is {0}", text3);
		string text4 = text.Substring(9, 4);
		Tracer.TraceLogInfo("Product id for the guid is {0}", text4);
		if ((string.Compare(text3, "1000000FF1CE", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text3, "0000000FF1CE", StringComparison.OrdinalIgnoreCase) == 0) && string.Compare(text2, "16", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(text4, productId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			Tracer.TraceLogInfo("The products are equal");
			Tracer.Leave("OfficeServerProductToProvision.IsEqual");
			return true;
		}
		Tracer.TraceLogInfo("The products are NOT equal");
		Tracer.Leave("OfficeServerProductToProvision.IsEqual");
		return false;
	}

	internal SharedEvaluatorModeProvisioner LoadProvisioner(TraceListener listener, SharedEvaluatorModeProvisioning parent, bool siteProvisioner)
	{
		Tracer.Enter("OfficeServerProductToProvision.LoadProvisioner");
		SharedEvaluatorModeProvisioner sharedEvaluatorModeProvisioner = null;
		if (listener == null)
		{
			throw new ArgumentNullException("listener");
		}
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		sharedEvaluatorModeProvisioner = ((!string.IsNullOrEmpty(provisionTypeName)) ? RetrieveTheProvisioner(listener, parent) : new SharedEvaluatorModeProvisioner(provisionerName, parent, listener));
		((SPEvaluatorModeProvisioning)parent).AddProvisioner((SPEvaluatorModeProvisioner)(object)sharedEvaluatorModeProvisioner, siteProvisioner);
		Tracer.Leave("OfficeServerProductToProvision.LoadProvisioner");
		return sharedEvaluatorModeProvisioner;
	}

	private SharedEvaluatorModeProvisioner RetrieveTheProvisioner(TraceListener listener, SharedEvaluatorModeProvisioning parent)
	{
		Tracer.Enter("OfficeServerProductToProvision.RetrieveTheProvisioner");
		if (listener == null)
		{
			throw new ArgumentNullException("listener");
		}
		Type[] types = new Type[3]
		{
			typeof(string),
			typeof(SharedEvaluatorModeProvisioning),
			typeof(TraceListener)
		};
		object[] parameters = new object[3] { provisionerName, parent, listener };
		Type type = Type.GetType(provisionTypeName, throwOnError: true, ignoreCase: true);
		if (null == type)
		{
			Tracer.TraceLogError("The assembly type for {0} is null", provisionTypeName);
			string message = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("EvalProvisioningCannotFindTheProvisioningAssembly"), new object[1] { provisionTypeName });
			throw new FileNotFoundException(message);
		}
		Tracer.TraceLogInfo("Type for assembly {0} is {1}.  Now, calling the constructor...", provisionTypeName, type.ToString());
		ConstructorInfo constructor = type.GetConstructor(types);
		if (null == constructor)
		{
			Tracer.TraceLogError("The constructor for {0} cannot be found", type.AssemblyQualifiedName);
			string message2 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("EvalProvisioningProvisioningAssemblyHasWrongConstructor"), new object[1] { provisionTypeName });
			throw new NotImplementedException(message2);
		}
		object obj = constructor.Invoke(parameters);
		if (obj == null)
		{
			Tracer.TraceLogError("The constructor for {0} failed to return a new instance of the object", type.AssemblyQualifiedName);
			string message3 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("EvalProvisioningProvisioningAssemblyCreationFailed"), new object[1] { provisionTypeName });
			throw new InvalidOperationException(message3);
		}
		Tracer.TraceLogInfo("Successfully invoked the constructor for assembly {0}.  Object returned is {1}", type.AssemblyQualifiedName, obj.ToString());
		Type baseType = obj.GetType().BaseType;
		if (null == baseType)
		{
			Tracer.TraceLogError("Type {0} does not inherit from {1}", obj.GetType().ToString(), "Microsoft.Office.Server.EvaluatorModeProvisioning.SharedEvaluatorModeProvisioner");
			string message4 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("EvalProvisioningProvisioningAssemblyDoesNotInherit"), new object[2] { provisionTypeName, "Microsoft.Office.Server.EvaluatorModeProvisioning.SharedEvaluatorModeProvisioner" });
			throw new NotImplementedException(message4);
		}
		if (baseType.Equals(typeof(SharedEvaluatorModeProvisioner)))
		{
			Tracer.TraceLogInfo("Type {0} inherits from {1}", obj.GetType().ToString(), "Microsoft.Office.Server.EvaluatorModeProvisioning.SharedEvaluatorModeProvisioner");
			Tracer.Leave("OfficeServerProductToProvision.RetrieveTheProvisioner");
			return (SharedEvaluatorModeProvisioner)obj;
		}
		Tracer.TraceLogError("Type {0} does not inherit from {1}", obj.GetType().ToString(), "Microsoft.Office.Server.EvaluatorModeProvisioning.SharedEvaluatorModeProvisioner");
		string message5 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("EvalProvisioningProvisioningAssemblyDoesNotInherit"), new object[2] { provisionTypeName, "Microsoft.Office.Server.EvaluatorModeProvisioning.SharedEvaluatorModeProvisioner" });
		throw new NotImplementedException(message5);
	}
}
