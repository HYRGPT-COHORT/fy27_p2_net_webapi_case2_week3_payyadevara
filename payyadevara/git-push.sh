#!/bin/bash

# Git Push Script for Week3 Pranathi Ayyadevara Project
# This script initializes git, adds all files, commits, and pushes to remote repository

echo "=== Git Push Script ==="
echo ""

# Check if git is initialized
if [ ! -d ".git" ]; then
	echo "Initializing Git repository..."
	git init
	echo "✓ Git initialized"
else
	echo "✓ Git already initialized"
fi

# Add remote repository
echo ""
echo "Setting up remote repository..."
git remote remove origin 2>/dev/null
git remote add origin https://github.com/Deloitte-UK-Innersource/week3-pranathi_ayyadevara.git
echo "✓ Remote repository added"

# Add all files
echo ""
echo "Adding all files to git..."
git add .
echo "✓ Files staged"

# Show status
echo ""
echo "Git Status:"
git status --short

# Commit changes
echo ""
read -p "Enter commit message (press Enter for default): " COMMIT_MSG
if [ -z "$COMMIT_MSG" ]; then
	COMMIT_MSG="Initial commit: Week 3 project with tests and fixes"
fi

echo ""
echo "Committing changes..."
git commit -m "$COMMIT_MSG"
echo "✓ Changes committed"

# Push to remote
echo ""
echo "Pushing to remote repository..."
echo "Note: You may be prompted for your GitHub credentials"
git branch -M main
git push -u origin main

echo ""
echo "=== Push Complete ==="
echo "Your project has been pushed to:"
echo "https://github.com/Deloitte-UK-Innersource/week3-pranathi_ayyadevara.git"
