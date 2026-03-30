ALTER PROCEDURE dbo.GET_USERS(
	@P_USER_ID VARCHAR(50),
	@P_PASSWORD VARCHAR(100)
)AS
BEGIN
	DROP TABLE IF EXISTS #temp_user;

	SELECT * INTO #temp_user FROM dbo.MST_USER
	WHERE USER_ID = @P_USER_ID
	AND PASSWORD = @P_PASSWORD
	AND IS_ACTIVE = 1
	;

	IF EXISTS(SELECT * FROM #temp_user) 
	BEGIN
		SELECT *, 1 AS IsSuccess, 'Successfully fetch data' AS Msg, NULL AS ErrorMessage  FROM #temp_user;
	END
	ELSE
	BEGIN
		SELECT 0 AS IsSuccess, 'User not found' AS Msg, 'User Not found' AS ErrorMessage;
	END
END

-- EXEC dbo.GET_USERS 'samarkar@example.com', '789';