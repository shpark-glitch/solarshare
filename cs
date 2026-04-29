import React, { useState, useMemo, useEffect } from 'react';
import { 
  Search, ChevronDown, ChevronRight, MessageSquare, Bell, HelpCircle, 
  Send, Plus, Minus, Info, X, AlertCircle, User, Lock, CheckCircle2, 
  Megaphone, Layers, ArrowLeft, FileText, Download, ArrowRight, SearchX,
  Mail, Phone, MessageCircle
} from 'lucide-react';

const App = () => {
  const [activeTab, setActiveTab] = useState('home');
  const [openFaq, setOpenFaq] = useState(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedNoticeId, setSelectedNoticeId] = useState(null);
  
  // 로그인 상태 시뮬레이션
  const [isLoggedIn, setIsLoggedIn] = useState(false);
  const [userInfo] = useState({ name: '김솔라', phone: '010-1234-5678', email: 'solar@example.com' });

  // 1. 공지사항 데이터
  const notices = [
    { 
      id: 1, 
      category: '안내', 
      subCategory: '약관변경', 
      isPinned: true, 
      title: '[중요] 서비스 이용약관 및 개인정보 처리방침 개정 안내', 
      date: '2024.04.20', 
      content: `안녕하세요. 솔라쉐어입니다. \n당사의 서비스를 이용해 주시는 고객 여러분께 깊은 감사의 말씀을 드립니다. \n\n개정된 약관은 2024년 5월 1일부터 효력이 발생합니다.`,
      attachments: [{ name: '2024_이용약관_개정안_비교표.pdf', size: '1.2MB', type: 'pdf' }]
    },
    { 
      id: 2, 
      category: '안내', 
      subCategory: '점검', 
      isPinned: true, 
      title: '정기 시스템 고도화 작업에 따른 서비스 일시 중단 안내', 
      date: '2024.04.18', 
      content: '보다 안정적인 서비스 제공을 위해 서버 점검 및 데이터베이스 최적화 작업을 진행합니다.',
      attachments: []
    },
    { 
      id: 3, 
      category: '안내', 
      subCategory: '이벤트', 
      isPinned: false, 
      title: '봄맞이 태양광 패널 무상 점검 이벤트 안내', 
      date: '2024.04.15', 
      content: '겨울 동안 쌓인 미세먼지와 황사를 씻어내고 발전 효율을 극대화할 수 있는 기회!',
      attachments: [{ name: '이벤트_신청_안내서.docx', size: '2.5MB', type: 'doc' }]
    },
    { 
      id: 4, 
      category: '안내', 
      subCategory: '업데이트', 
      isPinned: false, 
      title: '솔라쉐어 모니터링 앱 v2.1 업데이트 소식', 
      date: '2024.04.10', 
      content: '새로운 모니터링 위젯 기능과 다크 모드가 추가되었습니다.',
      attachments: []
    },
  ];

  // 2. 자주 묻는 질문 데이터
  const faqs = [
    { 
      id: 1, 
      depth1: '회원', depth2: '계정 정보', depth3: '수익금',
      question: '수익금 정산 계좌는 어떻게 변경하나요?', 
      answer: '마이페이지 > 수익 관리 > 정산 계좌 설정 메뉴에서 본인 명의의 계좌로 변경 가능합니다. 변경 시 익월 정산분부터 적용됩니다.' 
    },
    { 
      id: 2, 
      depth1: '회원', depth2: '이벤트', depth3: '리워드',
      question: '이웃 추천 캠페인 리워드는 언제 지급되나요?', 
      answer: '추천받은 지인이 설치 완료 및 검수를 마친 후 익월 15일에 포인트로 자동 지급됩니다.' 
    },
    { 
      id: 3, 
      depth1: '운영', depth2: '태양광 패널', depth3: '관리/청소',
      question: '패널 청소는 얼마나 자주 해야 하나요?', 
      answer: '일반적으로 분기별 1회를 권장하며, 황사나 송전 가루가 심한 봄철에는 월 1회 가벼운 물청소를 추천드립니다.' 
    },
  ];

  useEffect(() => {
    if (searchTerm) setSelectedNoticeId(null);
  }, [searchTerm]);

  const filteredNotices = useMemo(() => {
    const term = searchTerm.toLowerCase();
    const sorted = [...notices].sort((a, b) => b.isPinned - a.isPinned);
    if (!term) return sorted;
    return sorted.filter(n => 
      n.title.toLowerCase().includes(term) || n.content.toLowerCase().includes(term) ||
      n.category.toLowerCase().includes(term) || n.subCategory.toLowerCase().includes(term)
    );
  }, [searchTerm]);

  const filteredFaqs = useMemo(() => {
    const term = searchTerm.toLowerCase();
    if (!term) return faqs;
    return faqs.filter(f => 
      f.question.toLowerCase().includes(term) || f.answer.toLowerCase().includes(term) ||
      f.depth1.includes(term) || f.depth2.includes(term) || f.depth3.includes(term)
    );
  }, [searchTerm]);

  const totalResults = filteredNotices.length + filteredFaqs.length;

  const selectedNotice = useMemo(() => notices.find(n => n.id === selectedNoticeId), [selectedNoticeId]);
  const noticeNavigation = useMemo(() => {
    if (!selectedNoticeId) return { prev: null, next: null };
    const idx = notices.findIndex(n => n.id === selectedNoticeId);
    return { prev: notices[idx - 1] || null, next: notices[idx + 1] || null };
  }, [selectedNoticeId]);

  const TabButton = ({ id, label, icon: Icon, count }) => (
    <button
      onClick={() => { setActiveTab(id); setSelectedNoticeId(null); }}
      className={`flex items-center gap-2 px-6 py-3 rounded-full transition-all duration-300 relative ${
        activeTab === id ? 'bg-[#12124F] text-white shadow-lg shadow-[#12124F]/20' : 'bg-gray-50 text-gray-500 hover:bg-gray-100'
      }`}
    >
      <Icon size={18} />
      <span className="font-medium">{label}</span>
      {searchTerm && count !== undefined && (
        <span className={`ml-1 text-[10px] px-1.5 py-0.5 rounded-full ${activeTab === id ? 'bg-white/20 text-white' : 'bg-slate-200 text-slate-500'}`}>
          {count}
        </span>
      )}
    </button>
  );

  return (
    <div className="min-h-screen bg-slate-50/50 text-[#12124F] font-sans selection:bg-[#4D76CA]/20">
      {/* Header */}
      <nav className="sticky top-0 z-50 bg-white/80 backdrop-blur-md border-b border-slate-100">
        <div className="max-w-5xl mx-auto px-6 h-16 flex items-center justify-between">
          <div className="flex items-center gap-2 cursor-pointer" onClick={() => {setActiveTab('home'); setSelectedNoticeId(null); setSearchTerm('');}}>
            <div className="w-8 h-8 bg-[#12124F] rounded-lg flex items-center justify-center text-white font-bold shadow-sm">S</div>
            <span className="text-lg font-bold tracking-tight text-[#12124F]">SolarShare <span className="font-light text-slate-400">CS</span></span>
          </div>
          <button 
            onClick={() => setIsLoggedIn(!isLoggedIn)}
            className={`text-[10px] px-4 py-1.5 rounded-full font-bold transition-all border ${isLoggedIn ? 'bg-[#12124F] text-white border-[#12124F]' : 'bg-white text-[#4D76CA] border-[#4D76CA]'}`}
          >
            {isLoggedIn ? '김솔라님 (로그아웃)' : '로그인 시뮬레이션'}
          </button>
        </div>
      </nav>

      <main className="max-w-5xl mx-auto px-6 py-12">
        {/* Search Header */}
        {!selectedNoticeId && (
          <div className="text-center mb-12 animate-in fade-in duration-700">
            <h1 className="text-2xl md:text-3xl font-bold text-[#12124F] mb-4 tracking-tight">
              {searchTerm ? '통합 검색 결과' : '무엇을 도와드릴까요?'}
            </h1>
            <div className="relative max-w-xl mx-auto group">
              <Search className={`absolute left-5 top-1/2 -translate-y-1/2 transition-colors ${searchTerm ? 'text-[#4D76CA]' : 'text-slate-300'}`} size={20} />
              <input 
                type="text" 
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                placeholder="궁금한 내용을 검색해보세요"
                className="w-full pl-14 pr-12 py-4.5 bg-white border border-slate-200 rounded-[1.5rem] shadow-sm focus:outline-none focus:ring-4 focus:ring-[#4D76CA]/10 focus:border-[#4D76CA] transition-all placeholder:text-slate-300 text-lg"
              />
              {searchTerm && <button onClick={() => setSearchTerm('')} className="absolute right-5 top-1/2 -translate-y-1/2 text-slate-300 hover:text-slate-500"><X size={20} /></button>}
            </div>
          </div>
        )}

        {/* Tabs Navigation */}
        {!selectedNoticeId && (
          <div className="flex justify-center gap-2 mb-10 overflow-x-auto pb-2 scrollbar-hide">
            <TabButton id="home" label="센터 홈" icon={HelpCircle} />
            <TabButton id="notice" label="공지사항" icon={Bell} count={filteredNotices.length} />
            <TabButton id="faq" label="FAQ" icon={Info} count={filteredFaqs.length} />
            <TabButton id="qna" label="1:1 문의" icon={MessageSquare} />
          </div>
        )}

        <div className="bg-white rounded-[2.5rem] shadow-sm border border-slate-100 min-h-[500px] overflow-hidden">
          
          {/* Home View (Main Display) */}
          {activeTab === 'home' && !selectedNoticeId && (
            <div className="animate-in fade-in duration-500">
              <div className="p-8 md:p-12 space-y-12">
                {searchTerm && totalResults === 0 ? (
                  <div className="py-20 text-center">
                    <SearchX size={48} className="mx-auto text-slate-200 mb-4" />
                    <h3 className="text-xl font-bold text-slate-400">'{searchTerm}'에 대한 검색 결과가 없습니다.</h3>
                  </div>
                ) : (
                  <>
                    {/* Notice Section */}
                    <section>
                      <h2 className="text-sm font-bold text-slate-400 mb-6 flex items-center gap-2 uppercase tracking-widest">
                        <Megaphone size={14} className="text-[#4D76CA]" /> 주요 공지사항
                      </h2>
                      <div className="grid gap-3">
                        {filteredNotices.slice(0, 3).map(notice => (
                          <div 
                            key={notice.id} 
                            onClick={() => setSelectedNoticeId(notice.id)} 
                            className={`p-5 rounded-2xl border transition-all cursor-pointer flex items-center justify-between group ${notice.isPinned ? 'bg-[#4D76CA]/5 border-[#4D76CA]/10' : 'bg-slate-50/50 border-transparent hover:bg-slate-50'}`}
                          >
                            <div className="flex items-center gap-4 truncate">
                              <span className={`shrink-0 text-[10px] font-bold px-2 py-0.5 rounded ${notice.isPinned ? 'bg-[#12124F] text-white' : 'bg-slate-200 text-slate-500 uppercase'}`}>
                                {notice.isPinned ? '필독' : notice.subCategory}
                              </span>
                              <span className="text-slate-800 font-semibold group-hover:text-[#4D76CA] truncate">{notice.title}</span>
                            </div>
                            <ChevronRight size={18} className="text-[#4D76CA]/40" />
                          </div>
                        ))}
                      </div>
                    </section>

                    {/* FAQ Quick Links */}
                    <section>
                      <div className="flex justify-between items-center mb-6">
                        <h3 className="font-bold text-[#12124F] text-lg">가장 많이 찾는 질문</h3>
                        <button onClick={() => setActiveTab('faq')} className="text-xs text-[#4D76CA] font-bold">전체보기</button>
                      </div>
                      <div className="grid md:grid-cols-2 gap-4">
                        {filteredFaqs.slice(0, 4).map(faq => (
                          <div 
                            key={faq.id} 
                            onClick={() => {setActiveTab('faq'); setOpenFaq(faq.id);}} 
                            className="p-6 bg-slate-50/30 border border-slate-100 rounded-3xl hover:bg-white hover:border-[#4D76CA]/20 hover:shadow-md transition-all cursor-pointer group"
                          >
                            <div className="text-[10px] font-bold text-[#4D76CA]/50 uppercase mb-2">{faq.depth2}</div>
                            <p className="text-slate-700 font-semibold group-hover:text-[#4D76CA] leading-snug">{faq.question}</p>
                          </div>
                        ))}
                      </div>
                    </section>
                  </>
                )}
              </div>

              {/* [NEW] 고도화된 하단 상담 채널 안내 섹션 */}
              {!searchTerm && (
                <section className="bg-[#12124F]/5 border-t border-slate-100 p-8 md:p-12 animate-in slide-in-from-bottom-4 duration-1000">
                  <div className="max-w-4xl mx-auto">
                    <div className="text-center mb-10">
                      <h3 className="text-xl font-bold text-[#12124F]">원하시는 답변을 찾지 못하셨나요?</h3>
                      <p className="text-sm text-slate-400 mt-2">전문 상담원이 다양한 채널을 통해 친절하게 안내해 드립니다.</p>
                    </div>
                    
                    <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                      {/* Channel Talk (Kakao) */}
                      <div className="bg-white p-6 rounded-3xl shadow-sm border border-slate-100 flex flex-col items-center text-center group hover:border-[#4D76CA]/30 transition-all">
                        <div className="w-12 h-12 bg-yellow-400 rounded-2xl flex items-center justify-center text-white mb-4 shadow-sm group-hover:scale-110 transition-transform">
                          <MessageCircle size={24} fill="currentColor" />
                        </div>
                        <h4 className="font-bold text-slate-800 mb-1">채널톡 상담</h4>
                        <p className="text-xs text-slate-400 mb-4 leading-relaxed">카카오톡으로 실시간<br/>1:1 상담이 가능합니다.</p>
                        <button className="w-full py-2.5 bg-yellow-400 text-yellow-900 font-bold rounded-xl text-xs hover:bg-yellow-500 transition-colors">
                          채널톡 바로가기
                        </button>
                      </div>

                      {/* Email Channel */}
                      <div className="bg-white p-6 rounded-3xl shadow-sm border border-slate-100 flex flex-col items-center text-center group hover:border-[#4D76CA]/30 transition-all">
                        <div className="w-12 h-12 bg-[#4D76CA]/10 rounded-2xl flex items-center justify-center text-[#4D76CA] mb-4 shadow-sm group-hover:scale-110 transition-transform">
                          <Mail size={24} />
                        </div>
                        <h4 className="font-bold text-slate-800 mb-1">이메일 문의</h4>
                        <p className="text-sm font-medium text-slate-600 mb-1">help@solarshare.com</p>
                        <p className="text-[10px] text-slate-400 mb-4">24시간 접수 가능</p>
                        <button onClick={() => setActiveTab('qna')} className="w-full py-2.5 border border-slate-100 text-slate-500 font-bold rounded-xl text-xs hover:bg-slate-50 transition-colors">
                          문의 폼 작성하기
                        </button>
                      </div>

                      {/* Phone Channel */}
                      <div className="bg-white p-6 rounded-3xl shadow-sm border border-slate-100 flex flex-col items-center text-center group hover:border-[#4D76CA]/30 transition-all">
                        <div className="w-12 h-12 bg-[#12124F]/5 rounded-2xl flex items-center justify-center text-[#12124F] mb-4 shadow-sm group-hover:scale-110 transition-transform">
                          <Phone size={24} />
                        </div>
                        <h4 className="font-bold text-slate-800 mb-1">고객센터 전화</h4>
                        <p className="text-lg font-black text-[#12124F] mb-1">1588-0000</p>
                        <p className="text-[10px] text-slate-400 leading-relaxed">평일 09:00 - 18:00<br/>(주말 및 공휴일 휴무)</p>
                      </div>
                    </div>
                  </div>
                </section>
              )}
            </div>
          )}

          {/* Other Views Logic (Notice List, Detail, FAQ, QNA) 유지됨 */}
          {activeTab === 'notice' && !selectedNoticeId && (
            <div className="p-8 md:p-12 animate-in fade-in duration-500">
              <div className="flex items-center gap-3 mb-10">
                <Bell className="text-[#4D76CA]" size={28} />
                <h2 className="text-2xl font-bold text-[#12124F]">공지사항</h2>
              </div>
              <div className="space-y-3">
                {filteredNotices.map(notice => (
                  <div key={notice.id} onClick={() => setSelectedNoticeId(notice.id)} className={`p-6 rounded-3xl border transition-all cursor-pointer ${notice.isPinned ? 'bg-[#4D76CA]/5 border-[#4D76CA]/20' : 'bg-white border-slate-100 hover:bg-slate-50'}`}>
                    <div className="flex flex-col md:flex-row md:items-center gap-4">
                      <div className="flex items-center gap-2">
                        {notice.isPinned && <span className="bg-[#12124F] text-white text-[10px] font-black px-2 py-1 rounded-md">필독</span>}
                        <span className="text-[10px] font-bold text-[#4D76CA] bg-[#4D76CA]/10 px-2.5 py-1 rounded-md uppercase">{notice.subCategory}</span>
                      </div>
                      <h3 className={`text-lg flex-1 ${notice.isPinned ? 'font-bold' : 'font-medium'}`}>{notice.title}</h3>
                      <span className="text-sm text-slate-300">{notice.date}</span>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}

          {/* Notice Detail View */}
          {selectedNoticeId && selectedNotice && (
            <div className="p-8 md:p-16 animate-in fade-in duration-500">
              <button onClick={() => setSelectedNoticeId(null)} className="flex items-center gap-2 text-slate-400 hover:text-[#4D76CA] mb-10 group">
                <ArrowLeft size={18} className="group-hover:-translate-x-1 transition-transform" />
                <span className="text-sm font-medium">목록으로 돌아가기</span>
              </button>
              <article className="space-y-10">
                <header className="space-y-4">
                  <div className="flex items-center gap-2">
                    <span className="text-xs font-bold text-[#4D76CA] bg-[#4D76CA]/10 px-3 py-1 rounded-full uppercase tracking-tight">{selectedNotice.category} &rsaquo; {selectedNotice.subCategory}</span>
                    <span className="text-sm text-slate-300 ml-auto font-light">{selectedNotice.date}</span>
                  </div>
                  <h1 className="text-2xl md:text-3xl font-bold text-[#12124F] leading-tight break-keep">{selectedNotice.title}</h1>
                </header>
                <div className="h-px bg-slate-100 w-full"></div>
                <div className="text-slate-600 leading-relaxed min-h-[250px] whitespace-pre-wrap text-lg font-light">{selectedNotice.content}</div>
                
                {selectedNotice.attachments.length > 0 && (
                  <div className="bg-slate-50/50 p-6 rounded-3xl border border-slate-100 space-y-3">
                    <h4 className="text-sm font-bold text-slate-800 flex items-center gap-2 mb-2"><FileText size={18} className="text-[#4D76CA]"/> 첨부파일</h4>
                    {selectedNotice.attachments.map((file, i) => (
                      <div key={i} className="flex items-center justify-between bg-white p-4 rounded-2xl border border-slate-100 group cursor-pointer hover:border-[#4D76CA]/30 transition-all">
                        <div className="flex items-center gap-3">
                           <Download size={18} className="text-slate-300 group-hover:text-[#4D76CA]" />
                           <span className="text-sm font-bold text-slate-600 truncate">{file.name}</span>
                        </div>
                        <span className="text-[10px] text-slate-400 font-bold uppercase">{file.size}</span>
                      </div>
                    ))}
                  </div>
                )}
                
                <div className="grid md:grid-cols-2 gap-4 pt-8 border-t border-slate-100">
                  {noticeNavigation.prev ? <button onClick={() => setSelectedNoticeId(noticeNavigation.prev.id)} className="p-5 border border-slate-100 rounded-3xl text-left hover:bg-slate-50 transition-all flex items-center gap-4 group">
                    <ArrowLeft size={16} className="text-slate-300 group-hover:text-[#4D76CA]" />
                    <div className="overflow-hidden"><p className="text-[10px] font-bold text-slate-300 uppercase tracking-widest mb-1">이전글</p><p className="text-sm text-slate-600 truncate font-medium">{noticeNavigation.prev.title}</p></div>
                  </button> : <div></div>}
                  {noticeNavigation.next ? <button onClick={() => setSelectedNoticeId(noticeNavigation.next.id)} className="p-5 border border-slate-100 rounded-3xl text-right hover:bg-slate-50 transition-all flex items-center justify-end gap-4 group">
                    <div className="overflow-hidden"><p className="text-[10px] font-bold text-slate-300 uppercase tracking-widest mb-1">다음글</p><p className="text-sm text-slate-600 truncate font-medium">{noticeNavigation.next.title}</p></div>
                    <ArrowRight size={16} className="text-slate-300 group-hover:text-[#4D76CA]" />
                  </button> : <div></div>}
                </div>
              </article>
            </div>
          )}

          {/* FAQ & QNA Views 생략 (기존 로직 유지) */}
          {activeTab === 'faq' && !selectedNoticeId && (
            <div className="p-8 md:p-12 animate-in fade-in duration-500">
               <div className="flex items-center gap-3 mb-10"><Layers className="text-[#4D76CA]" size={28} /><h2 className="text-2xl font-bold text-[#12124F]">FAQ</h2></div>
               <div className="space-y-4">
                  {filteredFaqs.map(faq => (
                    <div key={faq.id} className={`border rounded-[2rem] overflow-hidden transition-all ${openFaq === faq.id ? 'border-[#4D76CA]/30' : 'border-slate-100'}`}>
                      <button onClick={() => setOpenFaq(openFaq === faq.id ? null : faq.id)} className={`w-full p-6 text-left flex items-center justify-between ${openFaq === faq.id ? 'bg-[#4D76CA]/5' : 'bg-white hover:bg-slate-50'}`}>
                        <div className="space-y-2">
                          <p className="text-[10px] font-bold text-slate-300 uppercase tracking-tight">{faq.depth1} &rsaquo; {faq.depth2}</p>
                          <div className="flex items-center gap-4"><span className="text-[#4D76CA] font-black text-xl">Q.</span><span className="font-semibold text-slate-700">{faq.question}</span></div>
                        </div>
                        {openFaq === faq.id ? <Minus size={20} className="text-[#4D76CA]"/> : <Plus size={20} className="text-slate-300"/>}
                      </button>
                      {openFaq === faq.id && <div className="p-8 bg-white border-t border-slate-50 text-slate-600 leading-relaxed flex gap-4 animate-in slide-in-from-top-2"><span className="text-[#4D76CA] font-black text-xl shrink-0">A.</span><p className="text-base font-light">{faq.answer}</p></div>}
                    </div>
                  ))}
               </div>
            </div>
          )}

          {activeTab === 'qna' && !selectedNoticeId && (
            <div className="p-12 max-w-2xl mx-auto animate-in fade-in duration-500">
              <div className="text-center mb-10"><div className="w-16 h-16 bg-[#12124F] text-white rounded-[1.5rem] flex items-center justify-center mx-auto mb-4 shadow-lg"><User size={28}/></div><h2 className="text-2xl font-bold">1:1 문의 접수</h2></div>
              <form className="space-y-6" onSubmit={(e) => e.preventDefault()}>
                <div className="grid md:grid-cols-2 gap-4">
                  <input type="text" disabled={isLoggedIn} value={isLoggedIn ? userInfo.name : ''} className="w-full p-4 bg-slate-50 border border-slate-100 rounded-2xl text-slate-400" />
                  <input type="tel" disabled={isLoggedIn} value={isLoggedIn ? userInfo.phone : ''} className="w-full p-4 bg-slate-50 border border-slate-100 rounded-2xl text-slate-400" />
                </div>
                {!isLoggedIn && <input type="password" placeholder="비밀번호 4자리" className="w-full p-4 border border-slate-200 rounded-2xl focus:border-[#4D76CA] outline-none" />}
                <textarea rows="5" className="w-full p-5 border border-slate-200 rounded-[1.5rem] focus:border-[#4D76CA] outline-none resize-none font-light" placeholder="문의 내용을 입력해 주세요."></textarea>
                <button className="w-full py-5 bg-[#12124F] text-white font-bold rounded-2xl hover:bg-[#4D76CA] transition-all flex items-center justify-center gap-2 shadow-xl shadow-[#12124F]/10"><Send size={18} /> 문의 내용 접수하기</button>
              </form>
            </div>
          )}
        </div>

        {/* Footer */}
        <footer className="mt-16 text-center space-y-4">
          <p className="text-xs text-slate-300 font-light">&copy; 2024 SolarShare Inc. All rights reserved.</p>
        </footer>
      </main>
    </div>
  );
};

export default App;
