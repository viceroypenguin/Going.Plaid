namespace Going.Plaid.Entity;

/// <summary>
/// <para>A list of supported Webhook Payload codes.</para>
/// </summary>
public enum WebhookCode
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "STATUS_UPDATED")]
	StatusUpdated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "USER_STATUS_UPDATED")]
	UserStatusUpdated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "REPORT_CREATED")]
	ReportCreated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "REPORT_UPDATED")]
	ReportUpdated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "REPORT_SYNDICATION_CREATED")]
	ReportSyndicationCreated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "DUPLICATE_DETECTED")]
	DuplicateDetected,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "STEP_UPDATED")]
	StepUpdated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "RETRIED")]
	Retried,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "TRANSACTIONS_REMOVED")]
	TransactionsRemoved,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "DEFAULT_UPDATE")]
	DefaultUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "SYNC_UPDATES_AVAILABLE")]
	SyncUpdatesAvailable,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "RECURRING_TRANSACTIONS_UPDATE")]
	RecurringTransactionsUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "HISTORICAL_UPDATE")]
	HistoricalUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INITIAL_UPDATE")]
	InitialUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "ISSUE_RESOLVED")]
	IssueResolved,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "AUTOMATICALLY_VERIFIED")]
	AutomaticallyVerified,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "VERIFICATION_EXPIRED")]
	VerificationExpired,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "WEBHOOK_UPDATE_ACKNOWLEDGED")]
	WebhookUpdateAcknowledged,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "PENDING_EXPIRATION")]
	PendingExpiration,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "ERROR")]
	Error,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "LOGIN_REPAIRED")]
	LoginRepaired,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "PRODUCT_READY")]
	ProductReady,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "PRODUCT_PERMISSIONS_REQUIRED")]
	ProductPermissionsRequired,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "BANK_TRANSFERS_EVENTS_UPDATE")]
	BankTransfersEventsUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "TRANSFER_EVENTS_UPDATE")]
	TransferEventsUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "LAYER_AUTHENTICATION_PASSED")]
	LayerAuthenticationPassed,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "PROTECT_USER_EVENT")]
	ProtectUserEvent,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "RECURRING_NEW_TRANSFER")]
	RecurringNewTransfer,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "RECURRING_TRANSFER_SKIPPED")]
	RecurringTransferSkipped,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "RECURRING_CANCELLED")]
	RecurringCancelled,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "END_CUSTOMER_OAUTH_STATUS_UPDATED")]
	EndCustomerOauthStatusUpdated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "PENDING_DISCONNECT")]
	PendingDisconnect,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "CONSENT_UPDATED")]
	ConsentUpdated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "PAYMENT_STATUS_UPDATE")]
	PaymentStatusUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "CONSENT_STATUS_UPDATE")]
	ConsentStatusUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "WALLET_TRANSACTION_STATUS_UPDATE")]
	WalletTransactionStatusUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "USER_PERMISSION_REVOKED")]
	UserPermissionRevoked,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "PLATFORM_ONBOARDING_UPDATE")]
	PlatformOnboardingUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INCOME_VERIFICATION")]
	IncomeVerification,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "USER_INCOME_VERIFICATION")]
	UserIncomeVerification,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INCOME_VERIFICATION_RISK_SIGNALS")]
	IncomeVerificationRiskSignals,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "USER_INCOME_VERIFICATION_RISK_SIGNALS")]
	UserIncomeVerificationRiskSignals,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "NEW_ACCOUNTS_AVAILABLE")]
	NewAccountsAvailable,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "DELIVERY_STATUS")]
	DeliveryStatus,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "LINK_CALLBACK")]
	LinkCallback,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "USER_ACCOUNT_REVOKED")]
	UserAccountRevoked,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "STATEMENTS_REFRESH_COMPLETE")]
	StatementsRefreshComplete,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INSIGHTS_UPDATED")]
	InsightsUpdated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "NSF_OVERDRAFT_DETECTED")]
	NsfOverdraftDetected,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "NEW_INCOME_STREAM_DETECTED")]
	NewIncomeStreamDetected,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "EXPECTED_DEPOSIT_MISSED")]
	ExpectedDepositMissed,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "LOW_BALANCE_DETECTED")]
	LowBalanceDetected,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "LARGE_DEPOSIT_DETECTED")]
	LargeDepositDetected,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "NEW_LOAN_PAYMENT_DETECTED")]
	NewLoanPaymentDetected,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "CASH_FLOW_INSIGHTS_UPDATED")]
	CashFlowInsightsUpdated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "BANK_INCOME_COMPLETE")]
	BankIncomeComplete,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "CHECK_REPORT_READY")]
	CheckReportReady,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "CHECK_REPORT_FAILED")]
	CheckReportFailed,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "UPGRADE_FAILED")]
	UpgradeFailed,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "USER_CHECK_REPORT_READY")]
	UserCheckReportReady,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "USER_CHECK_REPORT_FAILED")]
	UserCheckReportFailed,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "CRA_REPORT_UPDATED")]
	CraReportUpdated,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "CRA_REPORT_READY")]
	CraReportReady,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "PARTNER_INSIGHTS_COMPLETE")]
	PartnerInsightsComplete,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "PARTNER_INSIGHTS_ERROR")]
	PartnerInsightsError,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INCOME_VERIFICATION_REFRESH_RECONNECT_NEEDED")]
	IncomeVerificationRefreshReconnectNeeded,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "USER_INCOME_VERIFICATION_REFRESH_RECONNECT_NEEDED")]
	UserIncomeVerificationRefreshReconnectNeeded,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "BANK_INCOME_REFRESH_UPDATE")]
	BankIncomeRefreshUpdate,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "BANK_INCOME_REFRESH_COMPLETE")]
	BankIncomeRefreshComplete,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "EVENTS")]
	Events,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "ITEM_ADD_RESULT")]
	ItemAddResult,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "SESSION_FINISHED")]
	SessionFinished,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "SMS_MICRODEPOSITS_VERIFICATION")]
	SmsMicrodepositsVerification,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INSTITUTION_STATUS_ALERT_TRIGGERED")]
	InstitutionStatusAlertTriggered,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
