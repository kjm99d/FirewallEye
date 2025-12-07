# 🔥 FirewallEye

Windows 방화벽을 한눈에 관리하는 GUI 도구

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-purple)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)
![License](https://img.shields.io/badge/License-MIT-green)

## 소개

FirewallEye는 Windows 방화벽 규칙을 쉽고 직관적으로 관리할 수 있는 WPF 데스크톱 애플리케이션입니다. 복잡한 netsh 명령어나 Windows 방화벽 고급 설정 대신, 깔끔한 UI로 방화벽 규칙을 생성, 수정, 삭제할 수 있습니다.

## 주요 기능

### 📋 규칙 관리
- 모든 방화벽 규칙 목록 조회
- 규칙 생성/수정/삭제
- 규칙 활성화/비활성화
- 방향(인바운드/아웃바운드), 동작(허용/차단), 상태별 필터링
- 규칙 이름, 포트, 프로그램 검색

### 🔍 규칙 생성 마법사
- 4단계 마법사로 쉽게 규칙 생성
- 프로토콜(TCP/UDP/ICMP) 및 포트 설정
- 네트워크 프로필(도메인/개인/공용) 선택
- 원격 IP 주소 제한 (CIDR 표기법 지원)
- RDP, SSH, HTTP 등 빠른 템플릿 제공

### 🛡️ 보안 점검
- 위험한 방화벽 규칙 자동 탐지
- 위험도 분석 (높음/중간/낮음)
- 보안 개선 권장사항 제공

### 📊 포트 분석
- 특정 포트를 사용하는 규칙 분석
- 포트별 허용/차단 상태 확인

### 💾 백업 및 복원
- 현재 방화벽 규칙 JSON 파일로 백업
- 백업 파일에서 규칙 복원

## 스크린샷

```
┌─────────────────────────────────────────────────────────────┐
│  FirewallEye - 방화벽 관리                                    │
├─────────────────────────────────────────────────────────────┤
│  📋 규칙 목록 | 🔍 포트 분석 | 🛡️ 보안 점검 | 💾 백업/복원      │
├─────────────────────────────────────────────────────────────┤
│  필터         │  상태  │ 규칙 이름        │ 포트  │ 동작     │
│  ☑ 인바운드   │  ●    │ RDP 허용         │ 3389  │ 허용     │
│  ☑ 아웃바운드 │  ●    │ SSH 차단         │ 22    │ 차단     │
│  ☑ 허용      │  ○    │ HTTP 서버        │ 80    │ 허용     │
│  ☑ 차단      │  ●    │ HTTPS 서버       │ 443   │ 허용     │
└─────────────────────────────────────────────────────────────┘
```

## 시스템 요구사항

- Windows 10 이상
- .NET Framework 4.7.2
- 관리자 권한 필요 (방화벽 API 접근)

## 빌드 방법

```powershell
# Visual Studio 2019 이상 필요
# 솔루션 파일 열기
FirewallEye.sln

# 또는 명령줄 빌드
msbuild FirewallEye.sln /p:Configuration=Release
```

## 사용 방법

1. `FirewallEye.exe`를 **관리자 권한**으로 실행
2. 왼쪽 필터로 원하는 규칙 유형 선택
3. 규칙 더블클릭 또는 편집 버튼으로 수정
4. "+ 새 규칙" 버튼으로 새 규칙 생성

## 기술 스택

- **UI Framework**: WPF (Windows Presentation Foundation)
- **Architecture**: MVVM 패턴
- **Firewall API**: Windows Firewall COM API (HNetCfg.FwPolicy2)
- **Target Framework**: .NET Framework 4.7.2

## 라이선스

MIT License

---

# 🔥 FirewallEye (English)

A GUI tool for managing Windows Firewall at a glance

## Introduction

FirewallEye is a WPF desktop application that allows you to manage Windows Firewall rules easily and intuitively. Instead of complex netsh commands or Windows Firewall Advanced Settings, you can create, modify, and delete firewall rules with a clean UI.

## Key Features

### 📋 Rule Management
- View all firewall rules
- Create/Edit/Delete rules
- Enable/Disable rules
- Filter by direction (Inbound/Outbound), action (Allow/Block), status
- Search by rule name, port, program

### 🔍 Rule Creation Wizard
- Easy rule creation with 4-step wizard
- Protocol (TCP/UDP/ICMP) and port configuration
- Network profile selection (Domain/Private/Public)
- Remote IP restriction (CIDR notation supported)
- Quick templates for RDP, SSH, HTTP, etc.

### 🛡️ Security Check
- Automatic detection of risky firewall rules
- Risk analysis (High/Medium/Low)
- Security improvement recommendations

### 📊 Port Analysis
- Analyze rules using specific ports
- Check allow/block status by port

### 💾 Backup & Restore
- Backup current firewall rules to JSON file
- Restore rules from backup file

## System Requirements

- Windows 10 or later
- .NET Framework 4.7.2
- Administrator privileges required (for Firewall API access)

## Build

```powershell
# Requires Visual Studio 2019 or later
# Open solution file
FirewallEye.sln

# Or command line build
msbuild FirewallEye.sln /p:Configuration=Release
```

## Usage

1. Run `FirewallEye.exe` with **Administrator privileges**
2. Select rule type with left filter panel
3. Double-click rule or click edit button to modify
4. Click "+ New Rule" button to create new rule

## Tech Stack

- **UI Framework**: WPF (Windows Presentation Foundation)
- **Architecture**: MVVM Pattern
- **Firewall API**: Windows Firewall COM API (HNetCfg.FwPolicy2)
- **Target Framework**: .NET Framework 4.7.2

## License

MIT License
