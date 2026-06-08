using System;

namespace Microsoft.Office.Project.Server;

[Serializable]
public struct OpenProjectState
{
	public bool ReConnected { get; set; }

	public bool IsDocumentDirty { get; set; }

	public int EditingTimeout { get; set; }

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		OpenProjectState? openProjectState = obj as OpenProjectState?;
		if (ReConnected == openProjectState.Value.ReConnected && IsDocumentDirty == openProjectState.Value.IsDocumentDirty)
		{
			return EditingTimeout == openProjectState.Value.EditingTimeout;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(OpenProjectState obj1, OpenProjectState obj2)
	{
		return obj1.Equals(obj2);
	}

	public static bool operator !=(OpenProjectState obj1, OpenProjectState obj2)
	{
		return !obj1.Equals(obj2);
	}
}
