# Aptoide Android channel

Package: `com.goinggame.weijing`. Channel symbol: `Aptoide10`, runtime platform 10.
The full RSA public key is in `Unity/Assets/Mono/Core/AptoidePaymentConfig.cs`.

## Channel setup

Channel configuration follows the existing `Unity/Assets/Editor/Custom/BuildApk.cs`
workflow. Select **Custom > Build Android Aptoide10**. The builder copies
`F:/gitcustom/trunk_android/AndroidProject_WeiJing/Android/aptoide` to
`Assets/Plugins/Android`, applies only the Aptoide10 channel symbol, uses
`com.goinggame.weijing`, and builds an APK with the existing Google signing
configuration. Other channels keep their original menu entries and source folders.

The external `aptoide` profile is based on `google2`, with Aptoide dependencies
and repositories merged in. Its AAR entry is `com.goinggame.weijing.MainActivity`.
Google Play Games metadata is included. The Java source project has not been
modified or copied; if a native change is needed, the source is
`F:/gitcustom/trunk_android/AndroidProject_WeiJing_2022/AndroidProject/WeiJing_Google`.

There is no independent Tools/Aptoide menu or Unity/ChannelConfigs directory.
The external channel profile must be versioned in its own repository alongside
the existing Android channel profiles. Google Play Games login is enabled for
Aptoide10 as well as Google7; Google7 retains its own payment flow and AAB output.

## Payment flow

The existing consumable SKUs are `pay_1`, `pay_5`, `pay_10`, `pay_20`, `pay_30`,
`pay_50`, `pay_80`, and `pay_100`. Prices are read from Aptoide instead of assuming
USD values. Unavailable SKUs cannot be purchased.

1. The authenticated game server creates a random order associated with the
   role, zone and allowed product, and saves it before returning it to the SDK.
2. The SDK sends this server order as developerPayload and a hashed role ID as
   obfuscatedAccountId. This SDK version supports both fields.
3. The client journals purchased receipts, including multiple pending orders.
4. The server verifies the token using Aptoide's fixed HTTPS S2S endpoint. This
   endpoint does not require an API key. It checks paid state, token, SKU and
   server-generated developerPayload. Client-provided recharge amounts are not
   trusted.
5. The game applies the credit and records the granted order in UserInfo, so
   the balance and replay marker are stored in the same Mongo document. The
   existing M2D_SaveUnit RPC uses WaitForSave=true to await persistence. Order
   creation saves only UserInfoComponent; delivery saves UserInfoComponent,
   NumericComponent and DataCollationComponent, in that order. Account payment history is also
   deduplicated by order ID. Repeated confirmations do not grant again.
6. The client consumes only after receiving server confirmation. Local pending
   purchases are retried after reconnect, app focus and once per minute. SDK
   pending purchases are queried on connection/focus; receipts for another role
   are not submitted under the current role.

The Aptoide channel currently uses `StartConfig/Google` and the existing
international server recharge configuration. Deploy matching Server.Model and
Server.Hotfix together before testing the client. Four new outer opcodes
10935–10938 were appended; existing IDs were preserved. The temporary payment
save protocol was removed. M2D_SaveUnit in `Proto2/MongoMessage.proto` has an
optional bool WaitForSave (field 4). The default false keeps existing callers'
asynchronous save/reply behavior; true waits for persistence and returns errors.
The authoritative protocol sources are in `Proto2`; `Proto` is not used. Export with
`Proto2/win_startProtoExport.bat`, which runs `Bin2/Tools.dll`. The checked-in
Tools source also reads Proto2. This save refactor changes only Mongo/internal
protocol generation. OuterMessage.proto has a separate account-query block
ordering difference from the generated outer files; existing outer message IDs
were retained. Reconcile that ordering before a future full export to avoid
renumbering existing messages.

## SDK and build

Hot-loaded business code sends Model events for all Aptoide operations. The
adapter in `Assets/HotfixView/Custom/Aptoide_Billing.cs` uses reflection to probe
the optional manager in the existing `Unity.Mono` assembly, and only on Android.
Hot-loaded code must not directly reference the new Mono payment types or SDK:
older Android and iOS packages lack them, and enumerating hot-loaded types can
fail before a channel branch is executed. Missing support disables purchasing
and asks Aptoide users to update the app; other channels retain their own flow.
Enabling Aptoide payments requires a new base APK. Rebuild and publish the hot
code bundle to deliver this compatibility fix to existing packages. The Custom
folder is Git-ignored, so include the adapter and its meta file explicitly in
the project's existing Custom-source submission workflow.

Official Unity wrapper 4.0.0 is vendored at commit
`efbf247759d05f2e4582b4242f06f90a186805a1`, with its upstream license in
`Unity/Assets/ThirdParty/AptoideBilling/LICENSE.md` (GPL v3). The Android SDK
dependency is fixed at 1.5.0, as specified by that wrapper. Existing Gradle
templates were merged; Maven Central, Google and JitPack repositories are used.
The Java bridge is imported only for Aptoide10. Callback/JSON classes are
preserved for IL2CPP. Receipt/token logging in the wrapper was suppressed.

## Validation

The 2026-12-02 compatibility fix passed compilation of Model, ModelView, Hotfix,
HotfixView and combined Code.dll with Android and iOS preprocessor symbols.
The iOS check used iOS-compiled ThirdParty references and the cached Mono
reference assembly; it is not an Xcode/IL2CPP build. Metadata inspection found
no references to the new Mono payment types or the SDK in either fixed Code.dll.
The previous `Assets/Bundles/Code/Code.dll.bytes` still referenced the manager,
receipt and configuration types and must be rebuilt through the normal pipeline.
A temporary harness passed 20 checks without the new package types and 31 with
a simulated manager, including iOS bypass, callbacks, listener cleanup, pending
order filtering and argument forwarding. The harness and outputs were removed.

- `dotnet build Server/Hotfix/Server.Hotfix.csproj --no-restore`
- The temporary validation harness passed 19 purchase-validation checks.
- SDK, Mono, Model, ModelView, Hotfix and HotfixView passed
  compilation checks using Unity's Android compiler references, including
  Android player code paths.
- The Java bridge was compiled against the actual 1.5.0 artifacts and installed
  Android/Unity SDKs. This does not replace a full Gradle/IL2CPP APK build.

The temporary test harness, compiler-check script, generated validation
assemblies, downloaded validation dependencies and logs were subsequently
removed. Runtime code and SDK files remain; channel builds use BuildApk.cs.

## Remaining end-to-end checks

In Aptoide Connect, confirm that the eight SKUs were synchronized and add the
test wallet under Sandbox. Verify app ownership and login confirmation are
enabled. In Google configuration, authorize the actual Android signing
certificate for the same package; merely copying an AAR does not authorize a
new certificate. Use the same server-side Play Games identity mapping as the
existing Google version.

Test on Android with Google services: login, localized price, cancellation,
successful payment, delivery, consumption, lost callback, reconnect, changing
roles with a pending order, repeated verification, and repeat purchase after
consumption. Sandbox orders must be consumed within five minutes. No live
payments, production deployment, or store submission were performed.
