using System;

namespace Microsoft.Office.Project.Server.Library;

[Obsolete("The Version class is deprecated.")]
public class Version
{
	public static readonly Guid EntityTypeGuid = new Guid("0000519b-828d-4996-8bb7-8cfd02d5bde1");

	private static readonly char[] _InvalidCharacters = new char[16]
	{
		'/', '\\', '"', ';', ':', '<', '>', '|', '[', ']',
		',', '.', '?', '\'', '#', '*'
	};

	public static readonly int MAX_VERSION_NAME_LEN = 50;

	public static readonly Guid WorkingGuid = new Guid("34E87EEE-A225-486b-BCC5-82EAD4B18C7C");

	public static readonly Guid PublishedGuid = new Guid("C171F99F-E955-43b8-851B-2C775D91C4EC");

	public static char[] InvalidCharacters()
	{
		return (char[])_InvalidCharacters.Clone();
	}
}
