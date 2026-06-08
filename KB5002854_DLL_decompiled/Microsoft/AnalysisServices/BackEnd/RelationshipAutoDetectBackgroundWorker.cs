using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public class RelationshipAutoDetectBackgroundWorker : BackgroundWorker
{
	public enum TaskStatus
	{
		DetectionInProgress,
		DetectionCompleted,
		CreationInProgress,
		CreationCompleted,
		CreationFailed
	}

	private List<Relationship> relationshipsToBeCreated;

	private RelationshipDetectionArgs relationshipDetectionArgs;

	private DataModelingTable[] dimensionTables;

	private DataModelingTable[] measureGroupTables;

	private DataModelingSandbox sandbox;

	private bool detectionCompletedReported;

	private bool creationCompletedReported;

	private bool createDetectedRelationships;

	internal RelationshipDetectionArgs RelationshipDetectionArgs => relationshipDetectionArgs;

	internal DataModelingSandbox Sandbox => sandbox;

	public RelationshipAutoDetectBackgroundWorker(string[] dimensionTablesNames, string[] measureGroupTablesNames, DataModelingSandbox sandbox, bool createDetectedRelationships = true)
	{
		base.DoWork += BackgroundWorker_DoWork;
		base.RunWorkerCompleted += RelationshipAutoDetectBackgroundWorker_RunWorkerCompleted;
		base.WorkerSupportsCancellation = true;
		relationshipsToBeCreated = new List<Relationship>();
		detectionCompletedReported = false;
		creationCompletedReported = false;
		this.sandbox = sandbox;
		dimensionTables = GetDataModelingTablesFromList(dimensionTablesNames);
		measureGroupTables = GetDataModelingTablesFromList(measureGroupTablesNames);
		this.createDetectedRelationships = createDetectedRelationships;
		relationshipDetectionArgs = GetRelationshipDetectionArgs();
	}

	private void BackgroundWorker_DoWork(object sender, DoWorkEventArgs e)
	{
		CurrentGeminiThread.Type = GeminiThreadType.Main;
		ProgressChangedEventArgs e2 = new ProgressChangedEventArgs(0, TaskStatus.DetectionInProgress);
		OnProgressChanged(e2);
		DetectRelationship();
		RelationshipDetectionCompletedEventArgs e3 = new RelationshipDetectionCompletedEventArgs(relationshipsToBeCreated);
		OnProgressChanged(e3);
		detectionCompletedReported = true;
		ProgressChangedEventArgs e4 = new ProgressChangedEventArgs(50, TaskStatus.CreationInProgress);
		OnProgressChanged(e4);
		if (!relationshipDetectionArgs.CancelPending && createDetectedRelationships)
		{
			CreateOrOverrideRelationships();
		}
		else
		{
			RelationshipCreationCompletedEventArgs e5 = new RelationshipCreationCompletedEventArgs();
			OnProgressChanged(e5);
		}
		creationCompletedReported = true;
		CurrentGeminiThread.ResetThreadType();
	}

	private void RelationshipAutoDetectBackgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		if (!detectionCompletedReported)
		{
			RelationshipDetectionCompletedEventArgs e2 = new RelationshipDetectionCompletedEventArgs();
			OnProgressChanged(e2);
			detectionCompletedReported = true;
		}
		if (!creationCompletedReported)
		{
			RelationshipCreationCompletedEventArgs e3 = new RelationshipCreationCompletedEventArgs();
			OnProgressChanged(e3);
			creationCompletedReported = true;
		}
		_ = e.Error;
	}

	public RelationshipDetectionArgs GetRelationshipDetectionArgs()
	{
		RelationshipDetectionArgs relationshipDetectionArgs = new RelationshipDetectionArgs();
		if (sandbox.DatabaseCompatibilityLevel >= 1200)
		{
			relationshipDetectionArgs.MaxGraphs = 1000000;
			relationshipDetectionArgs.MaxScoreGap = 1.0;
			relationshipDetectionArgs.RelationshipDetectionFlavor = RelationshipDetectionFlavor.MultiPath;
			relationshipDetectionArgs.CandidateLocalScoreThreshold = 0.5;
			relationshipDetectionArgs.CrossFilterDirection = CrossFilterDirection.Both;
		}
		else
		{
			relationshipDetectionArgs.MaxGraphs = 1;
			relationshipDetectionArgs.MaxScoreGap = 0.0;
			relationshipDetectionArgs.RelationshipDetectionFlavor = RelationshipDetectionFlavor.SinglePath;
			relationshipDetectionArgs.CandidateLocalScoreThreshold = 0.5;
			relationshipDetectionArgs.CrossFilterDirection = CrossFilterDirection.Single;
		}
		return relationshipDetectionArgs;
	}

	private DataModelingTable[] GetDataModelingTablesFromList(IEnumerable<string> tableNames)
	{
		int num = 0;
		List<string> list = tableNames.Distinct().ToList();
		DataModelingTable[] array = new DataModelingTable[list.Count];
		foreach (string item in list)
		{
			DataModelingTable dataModelingTable = sandbox.Tables[item];
			if (dataModelingTable != null)
			{
				array[num++] = dataModelingTable;
			}
		}
		return array;
	}

	private int DetectRelationship()
	{
		relationshipsToBeCreated.Clear();
		int result = 0;
		if (measureGroupTables == null || dimensionTables == null)
		{
			return result;
		}
		RelationshipDetector relationshipDetector = RelationshipDetector.CreateDefaultDetector(Sandbox);
		if (relationshipDetector == null)
		{
			return 0;
		}
		RelationshipGraph.FilterOutConnectedMeasuresAndDimensions(measureGroupTables, dimensionTables, out var filteredMeasureGroupTables, out var filteredDimensionTables);
		IEnumerable<RelationshipDetectionResult> topRelationshipGraphs = relationshipDetector.GetTopRelationshipGraphs(filteredMeasureGroupTables, filteredDimensionTables, relationshipDetectionArgs);
		if (topRelationshipGraphs == null)
		{
			return 0;
		}
		RelationshipDetector.MergeGraphResults(topRelationshipGraphs, relationshipDetectionArgs.CrossFilterDirection, relationshipsToBeCreated);
		RelationshipGraph.CheckRelationshipsToBeCreated(relationshipsToBeCreated, ignoreExistingRelationships: false, requireActive: true, overrideExistingRelationships: true, out var result2);
		foreach (Relationship key in result2.Keys)
		{
			if (result2[key] != null)
			{
				relationshipsToBeCreated.Remove(key);
			}
		}
		return relationshipsToBeCreated.Count;
	}

	private void CreateOrOverrideRelationships()
	{
		if (relationshipsToBeCreated.Count > 0)
		{
			try
			{
				using SandboxTransaction sandboxTransaction = sandbox.CreateTransaction(new SandboxTransactionProperties
				{
					SkipNestedSynchronization = true
				});
				RelationshipGraph.CreateOrOverrideRelationships(relationshipsToBeCreated);
				sandboxTransaction.RequireSandboxRefresh();
				sandboxTransaction.Commit();
			}
			catch
			{
				ProgressChangedEventArgs e = new ProgressChangedEventArgs(100, TaskStatus.CreationFailed);
				OnProgressChanged(e);
				return;
			}
		}
		RelationshipCreationCompletedEventArgs e2 = new RelationshipCreationCompletedEventArgs(relationshipsToBeCreated);
		OnProgressChanged(e2);
	}
}
