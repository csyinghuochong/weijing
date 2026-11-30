# Aptoide Unity Billing SDK

Official version: release/4.0.0, commit efbf247759d05f2e4582b4242f06f90a186805a1.
Source: https://github.com/Aptoide/aptoide-unity-billing-sdk
License: LICENSE.md in this directory.

SDK C# sources are vendored here; its Java bridge is in
Assets/Plugins/Android/AptoideBillingSDKUnityBridge.java. Existing project Gradle
templates use the official native dependencies (billing 1.5.0).
The bridge is enabled only for the Aptoide10 channel. Raw receipt/token logging
in the C# callback receiver is suppressed locally.
