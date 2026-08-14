@echo off
REM Git Push Script for Week3 Pranathi Ayyadevara Project
REM This script initializes git, adds all files, commits, and pushes to remote repository

echo === Git Push Script ===
echo.

REM Check if git is initialized
if not exist ".git" (
	echo Initializing Git repository...
	git init
	echo * Git initialized
) else (
	echo * Git already initialized
)

REM Add remote repository
echo.
echo Setting up remote repository...
git remote remove origin 2>nul
git remote add origin https://github.com/Deloitte-UK-Innersource/week3-pranathi_ayyadevara.git
echo * Remote repository added

REM Add all files
echo.
echo Adding all files to git...
git add .
echo * Files staged

REM Show status
echo.
echo Git Status:
git status --short

REM Commit changes
echo.
set /p COMMIT_MSG="Enter commit message (press Enter for default): "
if "%COMMIT_MSG%"=="" set COMMIT_MSG=Initial commit: Week 3 project with tests and fixes

echo.
echo Committing changes...
git commit -m "%COMMIT_MSG%"
echo * Changes committed

REM Push to remote
echo.
echo Pushing to remote repository...
echo Note: You may be prompted for your GitHub credentials
git branch -M main
git push -u origin main

echo.
echo === Push Complete ===
echo Your project has been pushed to:
echo https://github.com/Deloitte-UK-Innersource/week3-pranathi_ayyadevara.git
echo.
pause
