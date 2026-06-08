using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Cobalt;

public class FileType
{
	public enum KnownId : uint
	{
		Unknown = 0u,
		Pdf = 1u,
		Pst = 2u,
		Ost = 3u,
		[KnownId(InfoFlags.Image, new FileTypeApp[] { })]
		Jpg = 4u,
		[KnownId(InfoFlags.Image, new FileTypeApp[] { })]
		Png = 5u,
		Zip = 6u,
		Mp3 = 7u,
		[KnownId(InfoFlags.Video, new FileTypeApp[] { })]
		Wmv = 8u,
		[KnownId(InfoFlags.Video, new FileTypeApp[] { })]
		Avi = 9u,
		[KnownId(InfoFlags.Video, new FileTypeApp[] { })]
		Mpg = 10u,
		[KnownId(InfoFlags.Image, new FileTypeApp[] { })]
		Tif = 11u,
		[KnownId(InfoFlags.Video, new FileTypeApp[] { })]
		Mov = 12u,
		Wma = 13u,
		Txt = 14u,
		[KnownId(InfoFlags.Image, new FileTypeApp[] { })]
		Bmp = 15u,
		Iso = 16u,
		Vhd = 17u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Word })]
		Doc = 18u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Word })]
		Dot = 19u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Word })]
		Docx = 20u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Word })]
		Docm = 21u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Word })]
		Dotx = 22u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Word })]
		Dotm = 23u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Word })]
		Docb = 24u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Excel })]
		Xls = 25u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Excel })]
		Xlt = 26u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Excel })]
		Xlm = 27u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Excel })]
		Xlsx = 28u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Excel })]
		Xlsm = 29u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Excel })]
		Xltx = 30u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Excel })]
		Xltm = 31u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Ppt = 32u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Pot = 33u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Pps = 34u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Pptx = 35u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Pptm = 36u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Potx = 37u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Potm = 38u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Ppam = 39u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Ppsx = 40u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Ppsm = 41u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Sldx = 42u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.PowerPoint })]
		Sldm = 43u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.OneNote })]
		One = 44u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.OneNote })]
		Onetoc = 45u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.OneNote })]
		Onetoc2 = 46u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.OneNote })]
		Onepkg = 47u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vsd = 48u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vss = 49u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vst = 50u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vsw = 51u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vdx = 52u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vsx = 53u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vtx = 54u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vsdx = 55u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vsdm = 56u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vssx = 57u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vssm = 58u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vstx = 59u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vstm = 60u,
		[KnownId(InfoFlags.OfficeFile, new FileTypeApp[] { FileTypeApp.Visio })]
		Vsl = 61u,
		LessCommon = 128u,
		Cdr = 129u,
		Bat = 130u,
		Dmg = 131u,
		Wav = 132u,
		[KnownId(InfoFlags.Image, new FileTypeApp[] { })]
		Jpeg = 133u,
		Html = 134u,
		Exe = 135u
	}

	[Flags]
	public enum InfoFlags
	{
		Nil = 0,
		OfficeFile = 1,
		Video = 2,
		Image = 4
	}

	public enum FileTypeApp
	{
		Nil,
		Word,
		PowerPoint,
		Excel,
		OneNote,
		Visio
	}

	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	private sealed class KnownIdAttribute : Attribute
	{
		public InfoFlags Flags { get; private set; }

		public FileTypeApp[] OwningApps { get; private set; }

		public KnownIdAttribute(InfoFlags flags, params FileTypeApp[] owningApps)
		{
			Flags = flags;
			OwningApps = owningApps;
		}
	}

	public static readonly FileType UnknownFileType;

	private static readonly Dictionary<KnownId, FileType> KnownFileTypes;

	public string Extension { get; private set; }

	public KnownId Id { get; private set; }

	public InfoFlags Flags { get; private set; }

	public ISet<FileTypeApp> OwningApps { get; private set; }

	public static FileType GetFromFilename(string filename)
	{
		if (string.IsNullOrEmpty(filename))
		{
			return UnknownFileType;
		}
		return Get(Path.GetExtension(filename));
	}

	public static FileType Get(string extension)
	{
		if (string.IsNullOrEmpty(extension) || !IsProperlyFormedExtension(extension))
		{
			return UnknownFileType;
		}
		FileType fileType = KnownFileTypes.Values.FirstOrDefault((FileType x) => x.HasExtension(extension));
		return fileType ?? new FileType(KnownId.Unknown, extension, InfoFlags.Nil, (ISet<FileTypeApp>)ImmutableHashSet<FileTypeApp>.Empty);
	}

	public static FileType Get(KnownId knownId)
	{
		if (KnownFileTypes.TryGetValue(knownId, out var value))
		{
			return value;
		}
		return UnknownFileType;
	}

	public static FileType GetFromUri(string uri, bool unknownIfInvalidUri)
	{
		if (uri != null)
		{
			try
			{
				return GetFromFilename(new Uri(uri).AbsolutePath);
			}
			catch (UriFormatException)
			{
				if (!unknownIfInvalidUri)
				{
					throw;
				}
			}
		}
		else if (!unknownIfInvalidUri)
		{
			throw new ArgumentNullException();
		}
		return UnknownFileType;
	}

	public static string GetFileTypeAsStringFromUri(string uri)
	{
		if (!string.IsNullOrEmpty(uri))
		{
			return GetFromUri(uri, unknownIfInvalidUri: false).ToString();
		}
		return UnknownFileType.ToString();
	}

	public bool HasExtension(string extension)
	{
		if (!IsProperlyFormedExtension(extension))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (Extension != null)
		{
			return Extension.Equals(extension, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public override string ToString()
	{
		return Extension ?? "Unknown";
	}

	public static bool IsProperlyFormedExtension(string extension)
	{
		if (!string.IsNullOrWhiteSpace(extension))
		{
			return extension.StartsWith(".");
		}
		return false;
	}

	private FileType(KnownId knownId, string extension, InfoFlags infoFlags, ISet<FileTypeApp> owningApps)
	{
		Id = knownId;
		Extension = extension;
		Flags = infoFlags;
		OwningApps = owningApps;
	}

	static FileType()
	{
		UnknownFileType = new FileType(KnownId.Unknown, string.Empty, InfoFlags.Nil, (ISet<FileTypeApp>)ImmutableHashSet<FileTypeApp>.Empty);
		KnownFileTypes = new Dictionary<KnownId, FileType>();
		FieldInfo[] fields = typeof(KnownId).GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public);
		foreach (FieldInfo fieldInfo in fields)
		{
			KnownIdAttribute knownIdAttribute = fieldInfo.GetCustomAttributes<KnownIdAttribute>().SingleOrDefault();
			FileType fileType = new FileType((KnownId)fieldInfo.GetRawConstantValue(), "." + fieldInfo.Name.ToLowerInvariant(), knownIdAttribute?.Flags ?? InfoFlags.Nil, (ISet<FileTypeApp>)((knownIdAttribute != null) ? ImmutableHashSet.CreateRange<FileTypeApp>((IEnumerable<FileTypeApp>)knownIdAttribute.OwningApps) : ImmutableHashSet<FileTypeApp>.Empty));
			KnownFileTypes.Add(fileType.Id, fileType);
		}
	}
}
