using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Xml.Linq;

namespace Microsoft.Office.CompliancePolicy.Classification;

public sealed class ClassificationService
{
	internal delegate ICAClassificationDefinitionCollection GetClassificationDefinitionsDelegate(RULE_PACKAGE_DETAILS rulePackage);

	private class ReadOnlyNoSeekStreamWrapper : IStream
	{
		private const int INVALIDFUNCTION = -2147287039;

		private const int BufferSize = 8192;

		private Stream stream;

		internal ReadOnlyNoSeekStreamWrapper(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (!stream.CanRead)
			{
				throw new ArgumentException("stream argument must allow reads");
			}
			this.stream = stream;
		}

		public void Clone(out IStream ppstm)
		{
			ppstm = null;
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		public void Commit(int grfCommitFlags)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		public void CopyTo(IStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten)
		{
			long num = 0L;
			long num2 = 0L;
			if (pstm != null)
			{
				int num3 = 0;
				IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)num3));
				byte[] array = new byte[8192];
				int num4 = 0;
				bool flag = false;
				while (!flag && cb > 0)
				{
					int count = (int)((cb > 8192) ? 8192 : cb);
					num4 = stream.Read(array, 0, count);
					num += num4;
					if (num4 > 0)
					{
						pstm.Write(array, num4, intPtr);
						num3 = Marshal.ReadInt32(intPtr);
						num2 += num3;
						cb -= num4;
					}
					else
					{
						flag = true;
					}
				}
			}
			if (pcbRead != IntPtr.Zero)
			{
				Marshal.WriteInt64(pcbRead, num);
			}
			if (pcbWritten != IntPtr.Zero)
			{
				Marshal.WriteInt64(pcbWritten, num2);
			}
		}

		public void LockRegion(long libOffset, long cb, int dwLockType)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		public void Read(byte[] pv, int cb, IntPtr pcbRead)
		{
			int val = stream.Read(pv, 0, cb);
			if (pcbRead != IntPtr.Zero)
			{
				Marshal.WriteInt32(pcbRead, val);
			}
		}

		public void Revert()
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		public void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		public void SetSize(long libNewSize)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		public void Stat(out System.Runtime.InteropServices.ComTypes.STATSTG pstatstg, int grfStatFlag)
		{
			pstatstg = new System.Runtime.InteropServices.ComTypes.STATSTG
			{
				type = 2,
				cbSize = stream.Length,
				grfLocksSupported = 0,
				grfStateBits = 0
			};
		}

		public void UnlockRegion(long libOffset, long cb, int dwLockType)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		public void Write(byte[] pv, int cb, IntPtr pcbWritten)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}
	}

	public const string ConfidenceLevelResultPropertyName = "AFF85B32-1BA9-4EDE-9286-F08A7EE5A421";

	public const string CountResultPropertyName = "BD770258-EA9C-4162-B79C-7AD408EC7CD5";

	public const string UniqueCountResultPropertyName = "C7BEF18E-AFB5-481A-88C0-866444E26299";

	public const string OffsetResultPropertyName = "ECB9F5E9-7EA9-4479-A0B9-3E8DBC21AEDE";

	private const int PerformanceLogIntervalInMinute = 10;

	private const string ClientString = "ClassificationService";

	private const string ClassificationPerformanceClientString = "ClassificationServicePerformance";

	public ConcurrentDictionary<ClassificationFlightId, bool> FlightStatus = new ConcurrentDictionary<ClassificationFlightId, bool>(new Dictionary<ClassificationFlightId, bool> { 
	{
		ClassificationFlightId.BugFixOM3080065,
		false
	} });

	private static readonly Guid OobPackageId = Guid.Empty;

	private static DateTime nextPerformanceLogTime = DateTime.MinValue;

	private static object perfLogLock = new object();

	private readonly string correlationId = Guid.NewGuid().ToString();

	private object lockObj = new object();

	private ClassificationConfiguration classificationConfiguration;

	private IClassificationRuleStore classificationRuleStore;

	private ExecutionLog executionLog;

	private IMicrosoftClassificationEngine classificationEngine;

	private bool enablePerformanceCollection;

	internal IMicrosoftClassificationEngine ClassificationEngine
	{
		get
		{
			if (classificationEngine == null)
			{
				lock (lockObj)
				{
					if (classificationEngine == null)
					{
						executionLog.LogOneEntry(ExecutionLog.EventType.Information, "ClassificationService", correlationId, "Initializing ClassificationEngine");
						classificationEngine = new MicrosoftClassificationEngine();
						classificationEngine.Init(classificationConfiguration.PropertyBag, classificationRuleStore);
					}
				}
			}
			return classificationEngine;
		}
		set
		{
			lock (lockObj)
			{
				executionLog.LogOneEntry(ExecutionLog.EventType.Information, "ClassificationService", correlationId, "Set ClassificationEngine.");
				classificationEngine = value;
			}
		}
	}

	internal GetClassificationDefinitionsDelegate GetClassificationDefinitionsCallback { get; set; }

	public ClassificationService(IClassificationRuleStore classificationRuleStore, ClassificationConfiguration classificationConfiguration, ExecutionLog executionLog)
		: this(classificationRuleStore, classificationConfiguration, executionLog, enablePerformanceCollection: false)
	{
	}

	public ClassificationService(IClassificationRuleStore classificationRuleStore, ClassificationConfiguration classificationConfiguration, ExecutionLog executionLog, bool enablePerformanceCollection)
	{
		if (classificationRuleStore == null)
		{
			throw new ArgumentNullException("classificationRuleStore");
		}
		if (classificationConfiguration == null)
		{
			throw new ArgumentNullException("classificationConfiguration");
		}
		if (executionLog == null)
		{
			throw new ArgumentNullException("executionLog");
		}
		this.classificationRuleStore = classificationRuleStore;
		this.classificationConfiguration = classificationConfiguration;
		this.executionLog = executionLog;
		this.enablePerformanceCollection = enablePerformanceCollection;
		if (this.enablePerformanceCollection)
		{
			this.classificationConfiguration.EnablePerformanceCollection();
		}
	}

	public bool Classify(IClassificationItem classificationItem)
	{
		if (classificationItem == null)
		{
			throw new ArgumentNullException("classificationItem");
		}
		return Classify(classificationItem.TenantId, classificationItem);
	}

	internal bool Classify(Guid customRuleSetId, IClassificationItem classificationItem)
	{
		if (classificationItem == null)
		{
			throw new ArgumentNullException("classificationItem");
		}
		Stream content = classificationItem.Content;
		if (content == null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Unable to classify [{0}] because content stream is null", new object[1] { classificationItem.ItemId });
			executionLog.LogOneEntry(ExecutionLog.EventType.Error, "ClassificationService", correlationId, text);
			throw new InvalidOperationException(text);
		}
		RULE_PACKAGE_DETAILS[] rulePackageDetails = GetRulePackageDetails(customRuleSetId);
		if (rulePackageDetails == null || rulePackageDetails.Length == 0)
		{
			executionLog.LogOneEntry(ExecutionLog.EventType.Error, "ClassificationService", correlationId, "Unable to classify [{0}]: no rules identified for classificationItem", classificationItem.ItemId);
			return false;
		}
		executionLog.LogOneEntry(ExecutionLog.EventType.Verbose, "ClassificationService", correlationId, "Classifying [{0}]", classificationItem.ItemId);
		ICAClassificationResultCollection classificationResults = ClassificationEngine.ClassifyTextStream(new ReadOnlyNoSeekStreamWrapper(content), (uint)rulePackageDetails.Length, rulePackageDetails);
		executionLog.LogOneEntry(ExecutionLog.EventType.Verbose, "ClassificationService", correlationId, "Setting classification results for [{0}]", classificationItem.ItemId);
		classificationItem.SetClassificationResults(classificationResults);
		if (enablePerformanceCollection)
		{
			lock (perfLogLock)
			{
				if (DateTime.UtcNow >= nextPerformanceLogTime)
				{
					nextPerformanceLogTime = DateTime.UtcNow.AddMinutes(10.0);
					try
					{
						LogClassificationEnginePerformance();
					}
					catch (Exception ex)
					{
						executionLog.LogOneEntry(ExecutionLog.EventType.Warning, "ClassificationServicePerformance", correlationId, "Log classification performance failed. Exception: [{0}]", ex);
					}
				}
			}
		}
		return true;
	}

	private RULE_PACKAGE_DETAILS[] GetRulePackageDetails(Guid tenantId)
	{
		List<RULE_PACKAGE_DETAILS> list = new List<RULE_PACKAGE_DETAILS>();
		foreach (RULE_PACKAGE_DETAILS tenantRulePackageId in GetTenantRulePackageIds(tenantId))
		{
			string[] packageDetails = GetPackageDetails(tenantRulePackageId);
			if (packageDetails != null && packageDetails.Length > 0)
			{
				list.Add(new RULE_PACKAGE_DETAILS
				{
					RulePackageID = tenantRulePackageId.RulePackageID,
					RulePackageSetID = tenantRulePackageId.RulePackageSetID,
					RuleIDs = packageDetails
				});
			}
		}
		return list.ToArray();
	}

	private IEnumerable<RULE_PACKAGE_DETAILS> GetTenantRulePackageIds(Guid tenantId)
	{
		yield return new RULE_PACKAGE_DETAILS
		{
			RulePackageID = OobPackageId.ToString("D"),
			RulePackageSetID = OobPackageId.ToString("D")
		};
		if (!(tenantId != OobPackageId))
		{
			yield break;
		}
		string[] tenantPackages = classificationRuleStore.GetRulePackageIds(tenantId);
		if (tenantPackages == null || tenantPackages.Length <= 0)
		{
			yield break;
		}
		string setId = tenantId.ToString("D");
		try
		{
			string[] array = tenantPackages;
			foreach (string packageId in array)
			{
				yield return new RULE_PACKAGE_DETAILS
				{
					RulePackageID = packageId,
					RulePackageSetID = setId
				};
			}
		}
		finally
		{
		}
	}

	private string[] GetPackageDetails(RULE_PACKAGE_DETAILS rulePackage)
	{
		IMicrosoftClassificationEngine classificationEngine = null;
		try
		{
			classificationEngine = ClassificationEngine;
		}
		catch (COMException exception)
		{
			executionLog.LogOneEntry(ExecutionLog.EventType.CriticalError, "ClassificationService", correlationId, exception, "Failed to initialize Classification Engine.");
			throw;
		}
		GetClassificationDefinitionsDelegate getClassificationDefinitionsDelegate = ((GetClassificationDefinitionsCallback != null) ? GetClassificationDefinitionsCallback : ((GetClassificationDefinitionsDelegate)((RULE_PACKAGE_DETAILS rp) => classificationEngine.GetClassificationDefinitions(ref rp))));
		ICAClassificationDefinitionCollection iCAClassificationDefinitionCollection = getClassificationDefinitionsDelegate(rulePackage);
		if (iCAClassificationDefinitionCollection == null || iCAClassificationDefinitionCollection.Count < 1)
		{
			return new string[0];
		}
		List<string> list = new List<string>();
		for (int num = 1; num <= iCAClassificationDefinitionCollection.Count; num++)
		{
			ICAClassificationDefinition iCAClassificationDefinition = iCAClassificationDefinitionCollection[num];
			string iD = iCAClassificationDefinition.ID;
			if (string.IsNullOrEmpty(iD))
			{
				executionLog.LogOneEntry(ExecutionLog.EventType.Warning, "ClassificationService", correlationId, "Skip empty sensitive type id.");
			}
			else if (classificationRuleStore.IsRuleDisabled(iD))
			{
				executionLog.LogOneEntry(ExecutionLog.EventType.Information, "ClassificationService", correlationId, "GetPackageDetails :: package set {0} package {1}: rule '{2}' is disabled by flight, skipped.", rulePackage.RulePackageSetID, rulePackage.RulePackageID, iD);
			}
			else
			{
				list.Add(iD);
			}
		}
		return list.ToArray();
	}

	private bool IsFeatureEnabled(ClassificationFlightId flightId)
	{
		if (FlightStatus.TryGetValue(flightId, out var value))
		{
			executionLog.LogOneEntry(ExecutionLog.EventType.Verbose, "ClassificationService", correlationId, "Classification feature {0} is {1}.", flightId, value ? "enabled" : "disabled");
			return value;
		}
		return false;
	}

	private void LogClassificationEnginePerformance()
	{
		string performanceDiagnostics = ClassificationEngine.GetPerformanceDiagnostics(PerformanceDiagnosticsType.PerformanceDiagnosticsAll);
		XDocument xDocument = XDocument.Load(new StringReader(performanceDiagnostics));
		Guid guid = Guid.NewGuid();
		foreach (XElement item in xDocument.Descendants("TextProcessor"))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("Id={0};TextProcessor={1}", guid, item.Attribute("id").Value));
			foreach (XElement item2 in item.Descendants())
			{
				stringBuilder.Append($";{item2.Name}={item2.Value}");
			}
			executionLog.LogOneEntry(ExecutionLog.EventType.Information, "ClassificationServicePerformance", correlationId, "{0}", stringBuilder.ToString());
		}
	}
}
