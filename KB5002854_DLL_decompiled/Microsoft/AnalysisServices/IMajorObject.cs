using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;

namespace Microsoft.AnalysisServices;

[Guid("90D7A9C4-CC18-4154-9207-0E2D414E1975")]
public interface IMajorObject : INamedComponent, IModelComponent, IComponent, IDisposable
{
	Server ParentServer { get; }

	Database ParentDatabase { get; }

	bool IsLoaded { get; }

	string Path { get; }

	Type BaseType { get; }

	ObjectReference ObjectReference { get; }

	void WriteRef(XmlWriter writer);

	void CreateBody();

	Hashtable GetDependents(Hashtable dependents);

	void Refresh(bool full, RefreshType type);

	bool DependsOn(IMajorObject obj);

	void Update();

	void Refresh();
}
