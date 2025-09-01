namespace System.Security.Claims
{
    public static class ClaimsExtensions
    {
        private const string claim_UserId = "UserId";
        private const string claim_UserName = "UserName";
        private const string claim_SessionId = "SessionId";

        private static Claim GetClaim(this ClaimsPrincipal principal, string type)
        {
            foreach (var _identity in principal.Identities)
            {
                if (_identity is ClaimsIdentity identity)
                {
                    foreach (var claim in identity.Claims)
                    {
                        if (claim.Type == type)
                            return claim;
                    }
                }
            }
            return null;
        }

        private static void RemoveClaim(this ClaimsPrincipal principal, Claim claim)
        {
            foreach (var _identity in principal.Identities)
                if (_identity is ClaimsIdentity identity)
                    identity.RemoveClaim(claim);
        }

        private static void RemoveClaim(this ClaimsPrincipal principal, string type)
        {
            for (; ; )
            {
                var claim = principal.GetClaim(type);
                if (claim == null) break;
                principal.RemoveClaim(claim);
            }
        }

        private static ClaimsIdentity GetClaimsIdentity(this ClaimsPrincipal principal, bool create)
        {
            foreach (var _identity in principal.Identities)
                if (_identity is ClaimsIdentity identity)
                    return identity;
            if (create)
            {
                var identity = new ClaimsIdentity();
                principal.AddIdentity(identity);
                return identity;
            }
            return null;
        }

        private static ClaimsPrincipal SetClaim(this ClaimsPrincipal principal, string type, string value)
        {
            principal.RemoveClaim(type);
            principal.GetClaimsIdentity(true).AddClaim(new Claim(type, value));
            return principal;
        }


        public static bool GetSessionId(this ClaimsPrincipal principal, out string sessionId)
        {
            sessionId = principal.GetClaim(claim_SessionId)?.Value;
            return sessionId != null;
        }

        public static ClaimsPrincipal SetSessionId(this ClaimsPrincipal principal, string sessionId) => principal.SetClaim(claim_SessionId, sessionId);

        public static string GetUserName(this ClaimsPrincipal principal) => principal.GetClaim(claim_UserName)?.Value;

        public static ClaimsPrincipal SetUserName(this ClaimsPrincipal principal, string username) => principal.SetClaim(claim_UserName, username);

        public static int? GetUserId(this ClaimsPrincipal principal) => principal.GetClaim(claim_UserId)?.Value?.ToInt32();

        public static bool GetUserId(this ClaimsPrincipal principal, out int userId)
        {
            userId = default;
            return principal.GetClaim(claim_UserId)?.Value?.ToInt32(out userId) ?? false;
        }

        public static ClaimsPrincipal SetUserId(this ClaimsPrincipal principal, int userId)=>principal.SetClaim(claim_UserId, userId.ToString());

        public static ClaimsPrincipal AddRole(this ClaimsPrincipal principal, string role)
        {
            var claim = principal.GetClaim(ClaimTypes.Role);
            if (claim?.Value != role)
                principal.GetClaimsIdentity(true).AddClaim(new Claim(ClaimTypes.Role, role));
            return principal;
        }

        public static ClaimsPrincipal SetValue(this ClaimsPrincipal principal, string name, string value) => principal.SetClaim(name, value);

        #region for DefaultScheme

        //private static string DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;

        //public static void SetDefaultScheme(this ClaimsPrincipal principal, string scheme) => DefaultScheme = scheme;

        //public static bool /********/ GetValue    /**/(this ClaimsPrincipal principal, string type, out string value /**/ ) => principal.GetValue(DefaultScheme, type, out value);
        //public static string /******/ GetValue    /**/(this ClaimsPrincipal principal, string type                   /**/ ) => principal.GetValue(DefaultScheme, type);
        //public static ClaimsPrincipal SetValue    /**/(this ClaimsPrincipal principal, string type, string value     /**/ ) => principal.SetValue(DefaultScheme, type, value);
        //public static ClaimsPrincipal SetValue    /**/(this ClaimsPrincipal principal, string name, object value     /**/ ) => principal.SetValue(DefaultScheme, name, value);

        //public static bool /********/ GetUserId   /**/(this ClaimsPrincipal principal, out int userId                /**/ ) => principal.GetValue(DefaultScheme, claim_UserId).ToInt32(out userId);
        //public static int? /********/ GetUserId   /**/(this ClaimsPrincipal principal                                /**/ ) => principal.GetValue(DefaultScheme, claim_UserId).ToInt32();
        //public static ClaimsPrincipal SetUserId   /**/(this ClaimsPrincipal principal, int userId                    /**/ ) => principal.SetValue(DefaultScheme, claim_UserId, userId);

        //public static bool /********/ GetSessionId/**/(this ClaimsPrincipal principal, out string sessionId          /**/ ) => principal.GetValue(DefaultScheme, claim_SessionId, out sessionId);
        //public static string /******/ GetSessionId/**/(this ClaimsPrincipal principal                                /**/ ) => principal.GetValue(DefaultScheme, claim_SessionId);
        //public static ClaimsPrincipal SetSessionId/**/(this ClaimsPrincipal principal, string sessionId              /**/ ) => principal.SetValue(DefaultScheme, claim_SessionId, sessionId);

        #endregion

        #region general

        //public static ClaimsIdentity GetIdentity(this ClaimsPrincipal principal, string scheme)
        //{
        //    principal.GetIdentity(scheme, out var identity, create: true);
        //    return identity;
        //}

        //public static bool GetIdentity(this ClaimsPrincipal principal, string scheme, out ClaimsIdentity result, bool create = false)
        //{
        //    if (principal != null)
        //    {
        //        foreach (var identity in principal.Identities)
        //        {
        //            if (identity.AuthenticationType == scheme)
        //            {
        //                result = identity;
        //                return true;
        //            }
        //        }
        //        if (create)
        //        {
        //            principal.AddIdentity(result = new ClaimsIdentity(scheme));
        //            return true;
        //        }
        //    }

        //    result = null;
        //    return false;
        //}

        //public static bool GetValue(this ClaimsIdentity identity, string type, out string value)
        //{
        //    foreach (var claim in identity.Claims)
        //    {
        //        if (claim.Type == type)
        //        {
        //            value = claim.Value;
        //            return true;
        //        }
        //    }

        //    value = null;
        //    return false;
        //}

        //public static ClaimsIdentity SetValue(this ClaimsIdentity identity, string type, string value)
        //{
        //    foreach (var claim in identity.Claims)
        //    {
        //        if (claim.Type == type)
        //        {
        //            if (claim.Value == value)
        //                return identity;
        //            identity.TryRemoveClaim(claim);
        //            break;
        //        }
        //    }
        //    identity.AddClaim(new Claim(type, value));
        //    return identity;
        //}

        //public static bool GetValue(this ClaimsPrincipal principal, string scheme, string type, out string value)
        //{
        //    if (principal.GetIdentity(scheme, out var identity, create: false))
        //        if (identity != null)
        //            return identity.GetValue(type, out value);

        //    value = null;
        //    return false;
        //}

        //public static string GetValue(this ClaimsPrincipal principal, string scheme, string type)
        //{
        //    GetValue(principal, scheme, type, out string value);
        //    return value;
        //}

        //public static ClaimsPrincipal SetValue(this ClaimsPrincipal principal, string scheme, string type, string value)
        //{
        //    if (principal.GetIdentity(scheme, out var identity, create: true))
        //        identity.SetValue(type, value);
        //    return principal;
        //}

        //public static ClaimsPrincipal SetValue(this ClaimsPrincipal principal, string scheme, string type, object value) => SetValue(principal, scheme, type, value?.ToString());

        #endregion
    }
}