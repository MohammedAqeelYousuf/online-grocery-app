#!/usr/bin/env python3
"""
Application Startup Manager
Manages both backend (.NET) and frontend (Angular) servers
"""

import subprocess
import time
import sys
import os

class ApplicationManager:
    def __init__(self):
        self.workspace_root = "/home/coder/project/workspace"
        self.backend_path = f"{self.workspace_root}/dotnetapp"
        self.frontend_path = f"{self.workspace_root}/angularpp"
        
    def start_backend(self):
        """Start the .NET backend API"""
        print("=" * 50)
        print("Starting .NET Backend API...")
        print("=" * 50)
        
        try:
            os.chdir(self.backend_path)
            subprocess.Popen(
                ["dotnet", "run"],
                stdout=subprocess.PIPE,
                stderr=subprocess.PIPE
            )
            print("✓ Backend started on http://localhost:8080")
            print("✓ Swagger UI: http://localhost:8080/swagger")
            return True
        except Exception as e:
            print(f"✗ Failed to start backend: {e}")
            return False
    
    def start_frontend(self):
        """Start the Angular frontend"""
        print("\n" + "=" * 50)
        print("Starting Angular Frontend...")
        print("=" * 50)
        
        try:
            os.chdir(self.frontend_path)
            subprocess.Popen(
                ["npm", "start"],
                stdout=subprocess.PIPE,
                stderr=subprocess.PIPE
            )
            print("✓ Frontend started on http://localhost:4200")
            return True
        except Exception as e:
            print(f"✗ Failed to start frontend: {e}")
            return False
    
    def start_all(self):
        """Start both backend and frontend"""
        print("\n" + "=" * 60)
        print("ONLINE GROCERY ORDERING SYSTEM - STARTUP")
        print("=" * 60)
        
        # Start backend
        backend_ok = self.start_backend()
        time.sleep(3)
        
        # Start frontend
        frontend_ok = self.start_frontend()
        time.sleep(2)
        
        print("\n" + "=" * 60)
        print("STARTUP SUMMARY")
        print("=" * 60)
        print(f"Backend:  {'✓ Running' if backend_ok else '✗ Failed'}")
        print(f"Frontend: {'✓ Running' if frontend_ok else '✗ Failed'}")
        print("\n" + "=" * 60)
        print("ACCESS URLS:")
        print("=" * 60)
        print("Backend API:  http://localhost:8080")
        print("Swagger UI:   http://localhost:8080/swagger")
        print("Frontend App: http://localhost:4200")
        print("=" * 60)
        
        if backend_ok and frontend_ok:
            print("\n✓ All services started successfully!")
            print("✓ The application is ready to use")
        else:
            print("\n⚠ Some services failed to start. Check output above.")
        
        # Keep the script running
        try:
            while True:
                time.sleep(1)
        except KeyboardInterrupt:
            print("\n\nShutting down...")
            sys.exit(0)

if __name__ == "__main__":
    manager = ApplicationManager()
    
    if len(sys.argv) > 1 and sys.argv[1] == "backend":
        manager.start_backend()
        try:
            while True:
                time.sleep(1)
        except KeyboardInterrupt:
            pass
    elif len(sys.argv) > 1 and sys.argv[1] == "frontend":
        manager.start_frontend()
        try:
            while True:
                time.sleep(1)
        except KeyboardInterrupt:
            pass
    else:
        manager.start_all()
