using System;
using Cobalt.Base;

namespace Cobalt.BlobStorage;

public class StoreUpdateOptions
{
	public static readonly StoreUpdateOptions Default = new StoreUpdateOptions();

	public static readonly StoreUpdateOptions DefaultMultiSession = new StoreUpdateOptions(TransactionContext.MultiSession);

	public static readonly StoreUpdateOptions DefaultFinalMultiSession = new StoreUpdateOptions(TransactionContext.FinalMultiSession);

	public TransactionContext TransactionContext { get; private set; }

	public string RequiredExistingEtag { get; private set; }

	public LockId? LockId { get; private set; }

	public StoreOptionsLockRequest LockRequest { get; private set; }

	public DateTime? LastModifiedTime { get; private set; }

	public VersioningBehavior VersioningBehavior { get; private set; }

	public ArrayGuid CellSchemaId { get; private set; }

	public StoreUpdateOptions(TransactionContext transactionContext = TransactionContext.Normal, string requiredExistingEtag = null, LockId? lockId = null, StoreOptionsLockRequest lockRequest = null, DateTime? lastModifiedTime = null, VersioningBehavior versioningBehavior = VersioningBehavior.Default, ArrayGuid? cellSchemaId = null)
	{
		TransactionContext = transactionContext;
		RequiredExistingEtag = requiredExistingEtag;
		LockId = lockId;
		LockRequest = lockRequest;
		LastModifiedTime = lastModifiedTime;
		VersioningBehavior = versioningBehavior;
		CellSchemaId = cellSchemaId ?? ArrayGuid.Empty;
	}

	public StoreUpdateOptions(StoreUpdateOptions optionsToModify, TransactionContext? transactionContext = null, string etagMatch = null, LockId? lockId = null, StoreOptionsLockRequest lockRequest = null, DateTime? lastModifiedTime = null, VersioningBehavior? versioningBehavior = null, ArrayGuid? cellSchemaId = null)
	{
		optionsToModify = optionsToModify ?? Default;
		TransactionContext = transactionContext ?? optionsToModify.TransactionContext;
		RequiredExistingEtag = etagMatch ?? optionsToModify.RequiredExistingEtag;
		LockId = lockId ?? optionsToModify.LockId;
		LockRequest = lockRequest ?? optionsToModify.LockRequest;
		LastModifiedTime = lastModifiedTime ?? optionsToModify.LastModifiedTime;
		VersioningBehavior = versioningBehavior ?? optionsToModify.VersioningBehavior;
		CellSchemaId = cellSchemaId ?? optionsToModify.CellSchemaId;
	}

	public static StoreUpdateOptions Merge(StoreUpdateOptions current, StoreUpdateOptions with, bool ignoreTransactionContext)
	{
		if (current == null)
		{
			return with;
		}
		if (with == null)
		{
			return current;
		}
		return new StoreUpdateOptions(ignoreTransactionContext ? current.TransactionContext : Utils.MergeValues(current.TransactionContext, with.TransactionContext, TransactionContext.Normal, treatNullValueAsNotSet: false), Utils.MergeValues(current.RequiredExistingEtag, with.RequiredExistingEtag), Utils.MergeValues(current.LockId, with.LockId), Utils.MergeValues(current.LockRequest, with.LockRequest), Utils.MergeValues(current.LastModifiedTime, with.LastModifiedTime, null, treatNullValueAsNotSet: false, Utils.ValueMergeBehavior.UseGreater), Utils.MergeValues(current.VersioningBehavior, with.VersioningBehavior, VersioningBehavior.Default), Utils.MergeValues(current.CellSchemaId, with.CellSchemaId));
	}
}
