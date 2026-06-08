using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public abstract class PostEventArgs : SerializableEventArgs, IPostEventArgs
{
}
