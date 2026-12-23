import { useState, useRef, useCallback, useEffect } from "react";
import { useApi } from "../hooks/useApi";
import { setToken } from "../utils/auth";
// import { setToken } from "../utils/auth";
// import { useApi } from "../hooks/useApi";
// import "../assets/css/Login.css";
// import IdentifierForm from "../components/auth/IdentifierForm";
// import OtpForm from "../components/auth/OtpForm";

// export function Login() {
//   const [step, setStep] = useState("identifier"); // "identifier" | "otp"
//   const [identifier, setIdentifier] = useState({ email: "", phone: "" });
//   const { request, error, loading } = useApi();

//   async function handleRequestOtp(email: string, phone: string) {
//     setIdentifier({ email, phone });
//     await request(
//       "POST",
//       "/auth/request-otp",
//       JSON.stringify({ email: email, phone: phone }),
//     );
//     setStep("otp");
//   }

//   async function handleVerify(code: string) {
//     const res = await request(
//       "POST",
//       "/auth/verify-otp",
//       JSON.stringify({ ...identifier, code }),
//     );
//     const { accessToken } = await res;
//     setToken(accessToken);
//     window.location.href = "/";
//   }

//   async function handleResend() {
//     await request(
//       "POST",
//       "/auth/resend-otp",
//       JSON.stringify({ ...identifier }),
//     );
//   }
//   return step === "identifier" ? (
//     <IdentifierForm onSubmit={handleRequestOtp} error={error} />
//   ) : (
//     <OtpForm onSubmit={handleVerify} onResend={handleResend} error={error} />
//   );
// }
// import React, { useState, useRef, useEffect, useCallback } from 'react';

/**
 * LoginScreen
 *
 * A two-step login flow:
 *   1. Collect an email or phone number, call `onRequestCode`.
 *      Expects that call to resolve on a 200 with an empty body,
 *      then moves to step 2.
 *   2. Collect a 6-digit code, call `onVerifyCode`.
 *      Expects that call to resolve with { success: boolean, message?: string }
 *      (adjust the shape to match your real function — see prop docs below).
 *
 * Props:
 *   onRequestCode(identifier: string) => Promise<void>
 *     Should throw (or reject) on failure so this component can show an error.
 *
 *   onVerifyCode(identifier: string, code: string) => Promise<{ success: boolean, message?: string }>
 *     Resolve with { success: true } on success, or { success: false, message }
 *     to show an inline error without throwing. You can also just throw on
 *     failure if that's simpler for your API layer — both are handled below.
 *
 *   onResendCode?(identifier: string) => Promise<void>
 *     Optional. Defaults to calling onRequestCode again if not provided.
 *
 *   resendCooldownSeconds?: number
 *     Optional. Defaults to 30.
 */

const CODE_LENGTH = 6;

function isEmail(value: string) {
  return /\S+@\S+\.\S+/.test(value);
}

function isPhone(value: string) {
  const digits = value.replace(/[^\d]/g, "");
  return digits.length >= 7 && /^[\d+\-\s()]+$/.test(value);
}

export function Login({ resendCooldownSeconds = 30 }) {
  const [step, setStep] = useState("identifier"); // 'identifier' | 'code'
  const [identifier, setIdentifier] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [code, setCode] = useState(Array(CODE_LENGTH).fill(""));
  const [cooldown, setCooldown] = useState(0);

  const inputRefs = useRef([]);
  const identifierInputRef = useRef(null);
  const { request } = useApi();

  async function handleRequestOtp(input: string) {
    setIdentifier(input);
    await request(
      "POST",
      "/auth/request-otp",
      JSON.stringify({ identifier: input }),
    );
    setStep("otp");
  }

  async function handleVerify(identifier: string, code: string) {
    const res = await request(
      "POST",
      "/auth/verify-otp",
      JSON.stringify({ identifier, code }),
    );
    const { accessToken } = await res;
    setToken(accessToken);
    window.location.href = "/";
  }

  async function handleResendOtp() {
    await request("POST", "/auth/resend-otp", JSON.stringify({ identifier }));
  }

  useEffect(() => {
    if (step === "identifier") {
      identifierInputRef.current?.focus();
    } else {
      inputRefs.current[0]?.focus();
    }
  }, [step]);

  useEffect(() => {
    if (cooldown <= 0) return;
    const t = setTimeout(() => setCooldown((c) => c - 1), 1000);
    return () => clearTimeout(t);
  }, [cooldown]);

  const identifierValid =
    isEmail(identifier.trim()) || isPhone(identifier.trim());

  const handleIdentifierSubmit = useCallback(
    async (e: any) => {
      e.preventDefault();
      if (!identifierValid || loading) return;

      setError("");
      setLoading(true);
      try {
        await handleRequestOtp(identifier.trim());
        setCode(Array(CODE_LENGTH).fill(""));
        setStep("code");
        setCooldown(resendCooldownSeconds);
      } catch (err: any) {
        setError(err?.message || "Something went wrong. Try again.");
      } finally {
        setLoading(false);
      }
    },
    [
      identifier,
      identifierValid,
      loading,
      handleRequestOtp,
      resendCooldownSeconds,
    ],
  );

  const submitCode = useCallback(
    async (fullCode: string) => {
      if (fullCode.length !== CODE_LENGTH || loading) return;
      setError("");
      setLoading(true);
      try {
        await handleVerify(identifier.trim(), fullCode);
        // if (result && result.success === false) {
        //   setError(result.message || "Incorrect code. Try again.");
        //   setCode(Array(CODE_LENGTH).fill(""));
        //   inputRefs.current[0]?.focus();
        // }
        // On success, parent is expected to handle navigation/session state.
      } catch (err: any) {
        setError(err?.message || "Incorrect code. Try again.");
        setCode(Array(CODE_LENGTH).fill(""));
        inputRefs.current[0]?.focus();
      } finally {
        setLoading(false);
      }
    },
    [identifier, loading, handleVerify],
  );

  const handleDigitChange = (index: number, value: string) => {
    const digit = value.replace(/[^\d]/g, "").slice(-1);
    const next = [...code];
    next[index] = digit;
    setCode(next);

    if (digit && index < CODE_LENGTH - 1) {
      inputRefs.current[index + 1]?.focus();
    }

    const fullCode = next.join("");
    if (fullCode.length === CODE_LENGTH) {
      submitCode(fullCode);
    }
  };

  const handleKeyDown = (
    index: number,
    e: React.KeyboardEvent<HTMLInputElement>,
  ) => {
    if (e.key === "Backspace" && !code[index] && index > 0) {
      inputRefs.current[index - 1]?.focus();
    }
  };

  const handlePaste = (e: React.ClipboardEvent<HTMLInputElement>) => {
    e.preventDefault();
    const pasted = e.clipboardData
      .getData("text")
      .replace(/[^\d]/g, "")
      .slice(0, CODE_LENGTH);
    if (!pasted) return;
    const next = Array(CODE_LENGTH).fill("");
    for (let i = 0; i < pasted.length; i++) next[i] = pasted[i];
    setCode(next);
    const lastIndex = Math.min(pasted.length, CODE_LENGTH) - 1;
    inputRefs.current[lastIndex]?.focus();
    if (pasted.length === CODE_LENGTH) {
      submitCode(pasted);
    }
  };

  const handleResend = async () => {
    if (cooldown > 0 || loading) return;
    setError("");
    setLoading(true);
    try {
      if (handleResendOtp) {
        await handleResendOtp();
      } else {
        await handleRequestOtp(identifier.trim());
      }
      setCode(Array(CODE_LENGTH).fill(""));
      inputRefs.current[0]?.focus();
      setCooldown(resendCooldownSeconds);
    } catch (err: any) {
      setError(err?.message || "Could not resend code. Try again.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={styles.page}>
      <div style={styles.card}>
        <div style={styles.brandMark} aria-hidden="true" />

        {step === "identifier" ? (
          <form onSubmit={handleIdentifierSubmit} noValidate>
            <h1 style={styles.heading}>Sign in</h1>
            <p style={styles.subheading}>
              Enter your email or phone number and we'll send you a code.
            </p>

            <label htmlFor="identifier" style={styles.label}>
              Email or phone number
            </label>
            <input
              id="identifier"
              ref={identifierInputRef}
              type="text"
              inputMode="email"
              autoComplete="username"
              value={identifier}
              onChange={(e) => setIdentifier(e.target.value)}
              placeholder="you@example.com or +1 555 000 1234"
              style={styles.textInput}
              disabled={loading}
            />

            {error && <p style={styles.error}>{error}</p>}

            <button
              type="submit"
              disabled={!identifierValid || loading}
              style={{
                ...styles.primaryButton,
                ...(!identifierValid || loading ? styles.buttonDisabled : {}),
              }}
            >
              {loading ? "Sending code…" : "Send code"}
            </button>
          </form>
        ) : (
          <div>
            <h1 style={styles.heading}>Enter your code</h1>
            <p style={styles.subheading}>
              We sent a 6-digit code to{" "}
              <strong style={styles.identifierText}>{identifier}</strong>.
            </p>

            <div style={styles.codeRow} onPaste={handlePaste}>
              {code.map((digit, i) => (
                <input
                  key={i}
                  ref={(el) => (inputRefs.current[i] = el)}
                  type="text"
                  inputMode="numeric"
                  maxLength={1}
                  value={digit}
                  onChange={(e) => handleDigitChange(i, e.target.value)}
                  onKeyDown={(e) => handleKeyDown(i, e)}
                  style={styles.codeInput}
                  disabled={loading}
                  aria-label={`Digit ${i + 1} of ${CODE_LENGTH}`}
                />
              ))}
            </div>

            {error && <p style={styles.error}>{error}</p>}
            {loading && <p style={styles.hint}>Verifying…</p>}

            <div style={styles.footerRow}>
              <button
                type="button"
                onClick={() => {
                  setStep("identifier");
                  setError("");
                  setCode(Array(CODE_LENGTH).fill(""));
                }}
                style={styles.linkButton}
                disabled={loading}
              >
                Change email or phone
              </button>

              <button
                type="button"
                onClick={handleResend}
                style={{
                  ...styles.linkButton,
                  ...(cooldown > 0 ? styles.linkDisabled : {}),
                }}
                disabled={cooldown > 0 || loading}
              >
                {cooldown > 0 ? `Resend code (${cooldown}s)` : "Resend code"}
              </button>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

const styles = {
  page: {
    minHeight: "100vh",
    display: "flex",
    alignItems: "center",
    justifyContent: "center",
    background: "#0F1115",
    fontFamily:
      '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif',
    padding: "24px",
  },
  card: {
    width: "100%",
    maxWidth: "380px",
    background: "#171A21",
    border: "1px solid #262A34",
    borderRadius: "14px",
    padding: "32px 28px",
    boxSizing: "border-box",
  },
  brandMark: {
    width: "10px",
    height: "10px",
    borderRadius: "50%",
    background: "#5B8CFF",
    marginBottom: "20px",
  },
  heading: {
    color: "#F2F3F5",
    fontSize: "22px",
    fontWeight: 600,
    margin: "0 0 8px 0",
  },
  subheading: {
    color: "#9AA1AC",
    fontSize: "14px",
    lineHeight: 1.5,
    margin: "0 0 24px 0",
  },
  identifierText: {
    color: "#D3D6DC",
    fontWeight: 600,
  },
  label: {
    display: "block",
    color: "#9AA1AC",
    fontSize: "13px",
    marginBottom: "8px",
  },
  textInput: {
    width: "100%",
    boxSizing: "border-box",
    background: "#0F1115",
    border: "1px solid #2C303A",
    borderRadius: "8px",
    padding: "12px 14px",
    color: "#F2F3F5",
    fontSize: "15px",
    outline: "none",
    marginBottom: "8px",
  },
  codeRow: {
    display: "flex",
    gap: "8px",
    marginBottom: "8px",
  },
  codeInput: {
    width: "100%",
    aspectRatio: "1 / 1",
    textAlign: "center",
    fontSize: "20px",
    background: "#0F1115",
    border: "1px solid #2C303A",
    borderRadius: "8px",
    color: "#F2F3F5",
    outline: "none",
  },
  error: {
    color: "#FF6B6B",
    fontSize: "13px",
    margin: "8px 0 0 0",
  },
  hint: {
    color: "#9AA1AC",
    fontSize: "13px",
    margin: "8px 0 0 0",
  },
  primaryButton: {
    width: "100%",
    marginTop: "16px",
    padding: "13px 16px",
    borderRadius: "8px",
    border: "none",
    background: "#5B8CFF",
    color: "#0F1115",
    fontSize: "15px",
    fontWeight: 600,
    cursor: "pointer",
  },
  buttonDisabled: {
    opacity: 0.5,
    cursor: "not-allowed",
  },
  footerRow: {
    display: "flex",
    justifyContent: "space-between",
    alignItems: "center",
    marginTop: "20px",
    flexWrap: "wrap",
    gap: "8px",
  },
  linkButton: {
    background: "none",
    border: "none",
    color: "#5B8CFF",
    fontSize: "13px",
    cursor: "pointer",
    padding: 0,
  },
  linkDisabled: {
    color: "#565B66",
    cursor: "not-allowed",
  },
};
