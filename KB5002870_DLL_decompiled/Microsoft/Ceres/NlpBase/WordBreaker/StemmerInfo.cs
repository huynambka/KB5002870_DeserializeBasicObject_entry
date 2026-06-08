using System;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.Common.Utils.Com;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal struct StemmerInfo : IEquatable<StemmerInfo>, IComResource<IStemmer>
{
	internal class Info
	{
		private const string ComponentName = "StemmerInfo";

		internal void Log(string message)
		{
			ULS.SendTraceTag(2220124u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "StemmerInfo: " + message);
		}
	}

	private const string StemmerIID = "EFBAF140-7F42-11CE-BE57-00AA0051FE20";

	private readonly string classId;

	private readonly string dll;

	private readonly string name;

	public string DllFileName => dll;

	public string Iid => "EFBAF140-7F42-11CE-BE57-00AA0051FE20";

	public string ClassId => classId;

	public string InterfaceName => name;

	internal StemmerInfo(string dll, string classId, string id)
	{
		this.classId = classId;
		this.dll = dll;
		name = id;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj.GetType() != typeof(StemmerInfo))
		{
			return false;
		}
		return Equals((StemmerInfo)obj);
	}

	public bool Equals(StemmerInfo other)
	{
		if (object.Equals(other.classId, classId))
		{
			return object.Equals(other.dll, dll);
		}
		return false;
	}

	public static bool operator ==(StemmerInfo info1, StemmerInfo info2)
	{
		return info1.Equals(info2);
	}

	public static bool operator !=(StemmerInfo info1, StemmerInfo info2)
	{
		return !info1.Equals(info2);
	}

	public override int GetHashCode()
	{
		return (((classId != null) ? classId.GetHashCode() : 0) * 397) ^ ((dll != null) ? dll.GetHashCode() : 0);
	}

	public IStemmer Load(string path)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return ComLoader.CreateInstanceFromDll<IStemmer>(Path.Combine(path, DllFileName), ClassId, Iid, new LogCallback(new Info().Log));
		}
		catch (Exception ex)
		{
			throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Failed to load istemmer {0}, ClassId:{1} IID:{2} from path {3}.", InterfaceName, ClassId, Iid, path), ex);
		}
	}

	public void Init(IStemmer instance)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		instance.Init(1000, out var _);
	}
}
