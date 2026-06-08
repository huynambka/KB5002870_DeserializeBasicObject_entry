using System;
using System.ComponentModel.Design;
using System.Web.UI;

namespace Microsoft.Web.Design.Server;

public interface IServerDocumentDesigner
{
	bool IncludeDesignerAttributes { get; set; }

	bool InteractiveMode { get; set; }

	void AddAssemblyReferences(string[] assemblyPaths);

	void AddCustomControlRegisterDirective(string tagPrefix, string tagNamespace, string tagAssembly);

	void AddUserControlRegisterDirective(string tagPrefix, string tagName, string src);

	IServerElementDesigner AddControlToZone(Control control, string zoneId, bool forceUseDesigner);

	IServerElementDesigner AddControlToZone(Control control, string zoneId);

	IServerElementDesigner CreateElementDesigner(IServerElementMarkup element, bool forceUseDesigner);

	IServerElementDesigner CreateElementDesigner(IServerElementMarkup element);

	IServerElementDesigner CreateNestedElementDesigner(IServerElementMarkup markup, IServerElementDesigner parentElement, int regionIndex, bool forceUseDesigner);

	void Destroy();

	string EvaluateExpression(string expression);

	RegisterDirectiveManager GetRegisterDirectiveManager();

	IDesignerHost GetDesignerHost();

	bool IsTagRegistered(string tagName);

	bool IsTagOfType(string tagName, Type type);

	void OnLoadComplete(bool bForce);

	Control ParseControl(string outerHtml);
}
