using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Annotation : ICloneable
{
	private RepositoryLocation scorecardLocation = RepositoryLocation.Empty();

	private Guid guid = Guid.Empty;

	private Guid configuredViewID = Guid.Empty;

	private string slice = string.Empty;

	private string owner = string.Empty;

	private string lastUpdatedBy = string.Empty;

	private DateTime createdOn;

	private DateTime lastUpdatedOn;

	private AnnotationCommentCollection comments = new AnnotationCommentCollection();

	private BpmPropertyCollection properties = new BpmPropertyCollection();

	private AnnotationVersions version;

	private string cellPath = string.Empty;

	internal static readonly string annotationKeyPrefix = "C4AF8757-A74A-4805-A012-9746A6CD402E";

	[XmlArray]
	public AnnotationCommentCollection Comments => comments;

	[XmlArray]
	public BpmPropertyCollection Properties => properties;

	public string Owner
	{
		get
		{
			return owner;
		}
		set
		{
			if (value == null || value.Trim().Length == 0)
			{
				throw new ArgumentException(string.Format(Helper.GetCurrentUICulture(), Helper.GetString("ErrorCode_Invalid_Objects_Fields", Helper.GetCurrentUICulture()), new object[2]
				{
					"Owner",
					GetType()
				}));
			}
			owner = value;
		}
	}

	public string LastUpdatedBy
	{
		get
		{
			return lastUpdatedBy;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			lastUpdatedBy = value;
		}
	}

	public string Slice
	{
		get
		{
			return slice;
		}
		set
		{
			slice = ((value == null) ? string.Empty : value);
		}
	}

	public DateTime CreatedOn
	{
		get
		{
			return createdOn;
		}
		set
		{
			createdOn = value;
		}
	}

	public DateTime LastUpdatedOn
	{
		get
		{
			return lastUpdatedOn;
		}
		set
		{
			lastUpdatedOn = value;
		}
	}

	public RepositoryLocation ScorecardLocation
	{
		get
		{
			return scorecardLocation;
		}
		set
		{
			if (RepositoryLocation.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException(string.Format(Helper.GetCurrentUICulture(), Helper.GetString("ErrorCode_Invalid_Objects_Fields", Helper.GetCurrentUICulture()), new object[2]
				{
					"ScorecardLocation",
					GetType()
				}));
			}
			scorecardLocation = value.Clone();
		}
	}

	public Guid ConfiguredViewID
	{
		get
		{
			return configuredViewID;
		}
		set
		{
			if (Guid.Empty == value)
			{
				throw new ArgumentException(string.Format(Helper.GetCurrentUICulture(), Helper.GetString("ErrorCode_Invalid_Objects_Fields", Helper.GetCurrentUICulture()), new object[2]
				{
					"ConfiguredViewID",
					GetType()
				}));
			}
			configuredViewID = value;
		}
	}

	public Guid Guid
	{
		get
		{
			return guid;
		}
		set
		{
			if (Guid.Empty == value)
			{
				throw new ArgumentException(string.Format(Helper.GetCurrentUICulture(), Helper.GetString("ErrorCode_Invalid_Objects_Fields", Helper.GetCurrentUICulture()), new object[2]
				{
					"AnnotationID",
					GetType()
				}));
			}
			guid = value;
		}
	}

	public string CellpathCoordinates
	{
		get
		{
			return cellPath;
		}
		set
		{
			cellPath = ((value == null) ? string.Empty : value);
		}
	}

	public AnnotationVersions Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	public Annotation()
	{
	}

	public Annotation(Guid configuredViewID, RepositoryLocation scorecardLocation, TupleCollection tupleCollection, string cellPath)
	{
		Init(configuredViewID, scorecardLocation, tupleCollection, cellPath);
	}

	internal Annotation(Annotation copy)
	{
		if (copy == null)
		{
			throw new ArgumentNullException("copy");
		}
		configuredViewID = copy.ConfiguredViewID;
		scorecardLocation = copy.scorecardLocation;
		guid = copy.Guid;
		slice = copy.Slice;
		owner = copy.Owner;
		createdOn = copy.CreatedOn;
		lastUpdatedBy = copy.LastUpdatedBy;
		lastUpdatedOn = copy.LastUpdatedOn;
		comments = copy.Comments.Clone() as AnnotationCommentCollection;
		properties = copy.Properties.Clone() as BpmPropertyCollection;
		cellPath = copy.cellPath;
		version = copy.version;
	}

	public object Clone()
	{
		return new Annotation(this);
	}

	public string GenerateKey()
	{
		return GenerateKey(ScorecardLocation, Slice.GetHashCode(), cellPath.GetHashCode());
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Comment comment in Comments)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[{0}];", new object[1] { comment.Message });
		}
		foreach (BpmProperty property in Properties)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[{0}:{1}];", new object[2]
			{
				property.DisplayName,
				property.ToString()
			});
		}
		return stringBuilder.ToString();
	}

	public void Validate()
	{
		if (Owner == null || Owner.Trim().Length == 0)
		{
			string msg = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidAnnotation_MissingFields", Helper.GetCurrentUICulture()), new object[3]
			{
				"Owner",
				GetType(),
				Guid
			});
			throw new BpmException(msg, ErrorCode.InvalidAnnotation);
		}
		if (string.IsNullOrEmpty(cellPath))
		{
			string msg2 = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidAnnotation_MissingFields", Helper.GetCurrentUICulture()), new object[3]
			{
				"CellpathCoordinates",
				GetType(),
				Guid
			});
			throw new BpmException(msg2, ErrorCode.InvalidAnnotation);
		}
		foreach (AnnotationComment comment in Comments)
		{
			comment.Validate();
		}
		foreach (BpmProperty property in Properties)
		{
			property.Validate();
		}
	}

	public static string GenerateSlice(TupleCollection tupleCollection)
	{
		StringCollection stringCollection = new StringCollection();
		if (tupleCollection != null)
		{
			foreach (Tuple item in tupleCollection)
			{
				foreach (Member dimensionMember in item.DimensionMembers)
				{
					stringCollection.Add(dimensionMember.UniqueName);
				}
			}
		}
		string text = string.Empty;
		if (stringCollection.Count != 0)
		{
			string[] array = new string[stringCollection.Count];
			stringCollection.CopyTo(array, 0);
			Array.Sort(array, new Comparer(Helper.GetCurrentUICulture()));
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (text.Length > 0)
				{
					text += ",";
				}
				text += text2;
			}
		}
		return text;
	}

	public static int GenerateSliceHashCode(TupleCollection tupleCollection)
	{
		return GenerateSlice(tupleCollection).GetHashCode();
	}

	public static string GenerateKey(RepositoryLocation scorecardLocation, TupleCollection tupleCollection, int cellPathHashCode)
	{
		return GenerateKey(scorecardLocation, GenerateSliceHashCode(tupleCollection), cellPathHashCode);
	}

	public static string GenerateKey(RepositoryLocation scorecardLocation, int sliceHashCode, int cellPathHashCode)
	{
		if (RepositoryLocation.IsNullOrEmpty(scorecardLocation))
		{
			throw new ArgumentNullException("scorecardLocation");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}_{1}_{2}_{3}", annotationKeyPrefix, scorecardLocation.GetHashCode().ToString(CultureInfo.CurrentCulture), sliceHashCode, cellPathHashCode);
		return stringBuilder.ToString();
	}

	public static string GenerateKeyPrefix(RepositoryLocation scorecardLocation)
	{
		if (RepositoryLocation.IsNullOrEmpty(scorecardLocation))
		{
			throw new ArgumentNullException("scorecardLocation");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
		{
			annotationKeyPrefix,
			scorecardLocation.GetHashCode().ToString(CultureInfo.CurrentCulture)
		});
		return stringBuilder.ToString();
	}

	public static string GenerateKeyPrefix()
	{
		return annotationKeyPrefix + "_";
	}

	private void Init(Guid configuredViewID, RepositoryLocation scorecardLocation, TupleCollection tupleCollection, string cellPath)
	{
		ConfiguredViewID = configuredViewID;
		ScorecardLocation = scorecardLocation;
		Guid = Guid.NewGuid();
		CellpathCoordinates = cellPath;
		Slice = GenerateSlice(tupleCollection);
	}
}
