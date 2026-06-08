using System;
using System.Collections;
using System.Xml;

namespace Microsoft.AnalysisServices.Tabular;

public interface IMajorObject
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
