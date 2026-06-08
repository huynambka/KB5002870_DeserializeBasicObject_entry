using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;

namespace Microsoft.AnalysisServices.Core;

[Guid("E2203D7F-FE31-4253-AC05-108033E25E91")]
internal interface IMajorObject : INamedComponent, IModelComponent, IComponent, IDisposable
{
	Server ParentServer { get; }

	Database ParentDatabase { get; }

	bool IsLoaded { get; }

	string Path { get; }

	Type BaseType { get; }

	IObjectReference ObjectReference { get; }

	void WriteRef(XmlWriter writer);

	void CreateBody();

	Hashtable GetDependents(Hashtable dependents);

	void Refresh(bool full, RefreshType type);

	bool DependsOn(IMajorObject obj);

	void Update();

	void Refresh();
}
