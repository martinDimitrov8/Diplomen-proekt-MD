import { useEffect, useMemo, useState, type FormEvent, type ReactNode } from 'react';
import {
  Activity, AlertCircle, ArrowDownRight, ArrowUpRight, Bell, CheckCircle2,
  ChevronDown, ChevronRight, CircleHelp, Clock3, LayoutDashboard, Map as MapIcon,
  MapPin, Plus, Search, Settings, ShieldCheck, SlidersHorizontal, Sparkles,
  TrafficCone, TreePine, Trash2, X, Zap,
} from 'lucide-react';  
import {
  getReports,
  getCategories,
  getReportById,
  createReport,
  getComments,
  createComment,
  type ApiReport,
  type ApiCategory,
  type ApiComment,
} from './api';
import { login, register, getCurrentUser, logout, type AuthUser } from './auth';
type Status = 'Нов сигнал' | 'В проверка' | 'Възложен' | 'В процес' | 'Решен' | 'Отхвърлен';
type IconType = 'road' | 'light' | 'trash' | 'park';
type Report = { id:string; title:string; category:string; address:string; date:string; status:Status; description:string; icon:IconType; color:string; x:number; y:number };
const statusClass: Record<Status,string> = {
  'Нов сигнал':'status-new', 'В проверка':'status-review', 'Възложен':'status-progress',
  'В процес':'status-progress', 'Решен':'status-done', 'Отхвърлен':'status-review'
};
const iconFor = (type:IconType) => type==='road'?<TrafficCone size={16}/>:type==='light'?<Zap size={16}/>:type==='trash'?<Trash2 size={16}/>:<TreePine size={16}/>;
const views: Record<string,string> = {overview:'Общ преглед',reports:'Всички сигнали',map:'Карта на сигналите',activity:'Актуализации',team:'Служебно табло',settings:'Настройки'};
const statusFromApi = (value:string|number):Status => {
  const v=String(value).toLowerCase();
  if (v==='0'||v==='submitted') return 'Нов сигнал';
  if (v==='1'||v==='underreview') return 'В проверка';
  if (v==='2'||v==='assigned') return 'Възложен';
  if (v==='3'||v==='inprogress') return 'В процес';
  if (v==='4'||v==='resolved') return 'Решен';
  if (v==='5'||v==='rejected') return 'Отхвърлен';
  return 'Нов сигнал';
};
const iconFromCategory = (category:string):IconType => {
  if (category.toLowerCase().includes('чист')) return 'trash';
  if (category.toLowerCase().includes('освет')) return 'light';
  if (category.toLowerCase().includes('парк')||category.toLowerCase().includes('зел')) return 'park';
  return 'road';
};
const colorFromIcon = (icon:IconType) => icon==='road'?'coral':icon==='light'?'amber':icon==='trash'?'blue':'green';
const formatDate = (date:string) => {
  const d=new Date(date);
  if (Number.isNaN(d.getTime())) return date;
  return d.toLocaleString('bg-BG',{day:'2-digit',month:'short',hour:'2-digit',minute:'2-digit'});
};
const mapReport = (r:ApiReport,index:number):Report => {
  const icon=iconFromCategory(r.category);
  return {id:r.id,title:r.title,category:r.category,address:r.address,date:formatDate(r.createdAtUtc),status:statusFromApi(r.status),description:r.description??'Заредете детайлите на сигнала, за да видите пълното описание.',icon,color:colorFromIcon(icon),x:20+((index*17)%65),y:25+((index*23)%55)};
};

export default function App() {
  const [comments, setComments] = useState<ApiComment[]>([]);
const [commentText, setCommentText] = useState('');
const [commentsLoading, setCommentsLoading] = useState(false);
const [commentSubmitting, setCommentSubmitting] = useState(false);
  const [reports,setReports]=useState<Report[]>([]);
  const [categories,setCategories]=useState<ApiCategory[]>([]);
  const [loading,setLoading]=useState(true);
  const [apiError,setApiError]=useState('');
  const [activeNav,setActiveNav]=useState('overview');
  const [query,setQuery]=useState('');
  const [statusFilter,setStatusFilter]=useState('Всички статуси');
  const [selected,setSelected]=useState<Report|null>(null);
  const [showNew,setShowNew]=useState(false);
  const [showFilters,setShowFilters]=useState(false);
  const [toast,setToast]=useState('');
  const [submitting,setSubmitting]=useState(false);
  const [formTitle,setFormTitle]=useState('');
  const [formCategory,setFormCategory]=useState('');
  const [formAddress,setFormAddress]=useState('');
  const [formDescription,setFormDescription]=useState('');
const [currentUser, setCurrentUser] = useState<AuthUser | null>(() => getCurrentUser());
const [showAuth, setShowAuth] = useState(false);
const [authMode, setAuthMode] = useState<'login' | 'register'>('login');
const [authEmail, setAuthEmail] = useState('');
const [authPassword, setAuthPassword] = useState('');
const [authFullName, setAuthFullName] = useState('');
const [authError, setAuthError] = useState('');
const [authSubmitting, setAuthSubmitting] = useState(false);
  const loadData=async()=>{
    setLoading(true);
    setApiError('');
    try {
      const [apiReports,apiCategories]=await Promise.all([getReports(),getCategories()]);
      setReports(apiReports.map(mapReport));
      setCategories(apiCategories);
      if(!formCategory&&apiCategories.length) setFormCategory(apiCategories[0].id);
    } catch(e) {
      setApiError(e instanceof Error?e.message:'Грешка при връзката с API.');
    } finally {setLoading(false);}
  };
  useEffect(()=>{void loadData();},[]);

  const filtered=useMemo(()=>reports.filter(r=>
    `${r.title} ${r.address} ${r.id} ${r.category}`.toLowerCase().includes(query.toLowerCase()) &&
    (statusFilter==='Всички статуси'||r.status===statusFilter)
  ),[reports,query,statusFilter]);

  const notify=(message:string)=>{setToast(message);window.setTimeout(()=>setToast(''),3200);};
const openCreateReport = () => {
  if (!currentUser) {
    setAuthMode('login');
    setAuthError('');
    setShowAuth(true);
    notify('Влез в профила си, за да подадеш сигнал.');
    return;
  }

  setShowNew(true);
};

const handleAuthSubmit = async (event: FormEvent) => {
  event.preventDefault();
  setAuthError('');

  if (!authEmail.trim() || !authPassword) {
    setAuthError('Попълни имейл и парола.');
    return;
  }

  if (authMode === 'register' && !authFullName.trim()) {
    setAuthError('Въведи своето име и фамилия.');
    return;
  }

  setAuthSubmitting(true);

  try {
    if (authMode === 'register') {
      await register({
        fullName: authFullName.trim(),
        email: authEmail.trim(),
        password: authPassword
      });
    }

    const response = await login(authEmail.trim(), authPassword);

    setCurrentUser(response.user);
    setShowAuth(false);
    setAuthEmail('');
    setAuthPassword('');
    setAuthFullName('');
    setAuthError('');

    notify(
      authMode === 'register'
        ? 'Регистрацията е успешна! Добре дошъл!'
        : 'Влязохте успешно в профила си!'
    );
  } catch (error) {
    setAuthError(
      error instanceof Error
        ? error.message
        : 'Възникна грешка при автентикацията.'
    );
  } finally {
    setAuthSubmitting(false);
  }
};

const handleLogout = () => {
  logout();
  setCurrentUser(null);
  setShowNew(false);
  setShowAuth(false);
  notify('Излязохте успешно от профила си.');
};

const userInitials = (name: string) =>
  name
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map(part => part[0]?.toUpperCase() ?? '')
    .join('');
  const openReport = async (report: Report) => {
  setSelected(report);
  setComments([]);
  setCommentText('');
  setCommentsLoading(true);

  try {
    const [details, reportComments] = await Promise.all([
      getReportById(report.id),
      getComments(report.id),
    ]);

    setSelected(current =>
      current?.id === report.id
        ? {
            ...current,
            description: details.description ?? current.description,
          }
        : current
    );

    setComments(reportComments);
  } catch (error) {
    notify(
      error instanceof Error
        ? error.message
        : 'Неуспешно зареждане на подробностите.'
    );
  } finally {
    setCommentsLoading(false);
  }
};
const submitComment = async (event: FormEvent) => {
  event.preventDefault();

  if (!selected || !commentText.trim()) {
    return;
  }

  setCommentSubmitting(true);

  try {
    const newComment = await createComment(
      selected.id,
      commentText.trim()
    );

    setComments(current => [...current, newComment]);
    setCommentText('');
    notify('Коментарът е добавен успешно!');
  } catch (error) {
    notify(
      error instanceof Error
        ? error.message
        : 'Неуспешно добавяне на коментар.'
    );
  } finally {
    setCommentSubmitting(false);
  }
};

  const submitReport=async(event:FormEvent)=>{
    event.preventDefault();
    if(formTitle.trim().length<6||formDescription.trim().length<20||!formAddress.trim()||!formCategory){
      notify('Попълни заглавие, категория, адрес и описание (минимум 20 знака).');return;
    }
    setSubmitting(true);
    try {
      
   await createReport({
  title: formTitle.trim(),
  description: formDescription.trim(),
  address: formAddress.trim(),
  categoryId: formCategory
});
      setShowNew(false);
      setFormTitle('');setFormDescription('');setFormAddress('');
      notify('Сигналът е записан успешно в базата данни!');
    } catch(e) {
      notify(e instanceof Error?e.message:'Неуспешно подаване на сигнала.');
    } finally {setSubmitting(false);}
  };

  const total=reports.length;
  const processing=reports.filter(r=>r.status==='Нов сигнал'||r.status==='В проверка').length;
  const inProgress=reports.filter(r=>r.status==='В процес'||r.status==='Възложен').length;
  const resolved=reports.filter(r=>r.status==='Решен').length;

  return <div className="app-shell">
    <aside className="sidebar">
      <div className="brand"><div className="brand-mark"><MapPin size={21}/></div><div><strong>urban<span>signals</span></strong><small>Градът, в който живеем</small></div></div>
      <div className="workspace"><div className="workspace-badge">С</div><div className="workspace-copy"><strong>Градска среда</strong><small>Реални данни от API</small></div><ChevronDown size={15}/></div>
      <div className="nav-label">РАБОТНО ПРОСТРАНСТВО</div>
      <nav className="nav-list">
        <NavButton active={activeNav==='overview'} onClick={()=>setActiveNav('overview')} icon={<LayoutDashboard/>} label="Общ преглед"/>
        <NavButton active={activeNav==='reports'} onClick={()=>setActiveNav('reports')} icon={<AlertCircle/>} label="Всички сигнали" count={reports.length}/>
        <NavButton active={activeNav==='map'} onClick={()=>setActiveNav('map')} icon={<MapIcon/>} label="Карта на сигналите"/>
        <NavButton active={activeNav==='activity'} onClick={()=>setActiveNav('activity')} icon={<Activity/>} label="Актуализации" dot/>
      </nav>
      <div className="nav-label nav-label-gap">УПРАВЛЕНИЕ</div>
      <nav className="nav-list">
        <NavButton active={activeNav==='team'} onClick={()=>setActiveNav('team')} icon={<ShieldCheck/>} label="Служебно табло"/>
        <NavButton active={activeNav==='settings'} onClick={()=>setActiveNav('settings')} icon={<Settings/>} label="Настройки"/>
      </nav>
      <div className="sidebar-bottom"><div className="help-card"><div className="help-icon"><CircleHelp size={18}/></div><strong>Нуждаеш се от помощ?</strong><p>Виж как работи платформата и как се проследява сигнал.</p><button onClick={()=>notify('Помощният раздел ще бъде реализиран в следващ етап.')}>Център за помощ <ChevronRight size={14}/></button></div><div className="profile">
  <div className="avatar">
    {currentUser ? userInitials(currentUser.fullName) : 'Г'}
  </div>

  <div className="profile-copy">
    <strong>{currentUser?.fullName ?? 'Гост'}</strong>
    <small>{currentUser?.email ?? 'Не сте влезли'}</small>
  </div>

  <button
    className="icon-btn"
    aria-label={currentUser ? 'Изход' : 'Вход'}
    title={currentUser ? 'Изход от профила' : 'Вход'}
    onClick={() => {
      if (currentUser) {
        handleLogout();
      } else {
        setAuthMode('login');
        setAuthError('');
        setShowAuth(true);
      }
    }}
  >
    <ChevronDown size={16}/>
  </button>
</div></div>
    </aside>
    <main className="main-area">
      <header className="topbar"><div className="breadcrumb"><span>Градска среда</span><ChevronRight size={14}/><strong>{views[activeNav]}</strong></div><div className="top-actions"><div className="demo-pill"><i/>API РЕЖИМ</div><button className="icon-btn notification-btn" aria-label="Известия" onClick={()=>notify('Няма реализирани известия засега.')}><Bell size={18}/><i/></button><button
  className="top-avatar"
  aria-label="Потребител"
  title={currentUser?.fullName ?? 'Вход'}
  onClick={() => {
    if (currentUser) {
      handleLogout();
    } else {
      setAuthMode('login');
      setAuthError('');
      setShowAuth(true);
    }
  }}
>
  {currentUser ? userInitials(currentUser.fullName) : 'ВХ'}
</button></div></header>
      <div className="page-content">
        <section className="page-heading"><div><div className="eyebrow"><Sparkles size={14}/> ПАНЕЛ НА ГРАДСКАТА СРЕДА</div><h1>
  {activeNav === 'overview'
    ? `Добре дошъл${currentUser ? ', ' + currentUser.fullName : ''}`
    : views[activeNav]}
</h1><p>{activeNav==='overview'?'Ето какво се случва във вашия град днес.':'Прегледай подадените сигнали и текущия им статус.'}</p></div><button className="primary-btn" onClick={openCreateReport}><Plus size={18}/> Подай сигнал</button></section>
        {apiError&&<div className="empty-state" style={{marginBottom:16}}>{apiError} <button onClick={()=>void loadData()}>Опитай отново</button></div>}
        <section className="stats-grid">
          <StatCard title="Общо сигнали" value={String(total)} note="в базата данни" icon={<AlertCircle/>} tint="blue" trend="API"/>
          <StatCard title="За обработка" value={String(processing)} note="нови и проверявани" icon={<Clock3/>} tint="amber" trend="реални"/>
          <StatCard title="В процес" value={String(inProgress)} note="възложени и работни" icon={<Activity/>} tint="violet" trend="реални"/>
          <StatCard title="Успешно решени" value={String(resolved)} note="решени сигнали" icon={<CheckCircle2/>} tint="green" trend="реални"/>
        </section>
        <section className="insight-banner"><div className="insight-symbol"><Sparkles size={19}/></div><div className="insight-copy"><strong>Градът се променя с всеки сигнал.</strong><span>Заедно можем да направим кварталите по-чисти, по-безопасни и по-приятни.</span></div><div className="insight-metric"><span>Регистрирани сигнали</span><strong>{total} <small>общо</small></strong><em><ArrowDownRight size={14}/> Данни от SQL базата</em></div></section>
        <div className="content-grid">
          <section className="panel map-panel"><div className="panel-head"><div><h2>Сигнали на картата</h2><p>Схематичен преглед на реалните сигнали</p></div><button className="quiet-btn" onClick={()=>setActiveNav('map')}>Отвори картата <ChevronRight size={15}/></button></div>
            <div className="map-stage"><div className="map-bg"><div className="map-block block-one"/><div className="map-block block-two"/><div className="map-block block-three"/><div className="map-block block-four"/><div className="map-river"/><div className="map-park park-one"/><div className="map-park park-two"/><div className="road road-one"/><div className="road road-two"/><div className="road road-three"/><div className="road road-four"/><div className="road road-five"/><div className="map-label label-one">ЦЕНТЪР</div><div className="map-label label-two">ПАРК</div><div className="map-label label-three">ГРАДСКА СРЕДА</div>{reports.slice(0,5).map(r=><button key={r.id} className={`map-pin ${r.color}`} style={{left:`${r.x}%`,top:`${r.y}%`}} aria-label={`Отвори ${r.id}`} onClick={()=>void openReport(r)}>{iconFor(r.icon)}</button>)}<div className="map-controls"><button aria-label="Приближи" onClick={()=>notify('Схематичната карта няма мащабиране.')}>+</button><button aria-label="Отдалечи" onClick={()=>notify('Схематичната карта няма мащабиране.')}>−</button></div><div className="map-credit">Схематична карта · координатите не са визуализирани</div></div></div>
            <div className="map-legend"><span><i className="legend-dot coral"/>Пътища</span><span><i className="legend-dot amber"/>Осветление</span><span><i className="legend-dot blue"/>Чистота</span><span><i className="legend-dot green"/>Зелени площи</span></div>
          </section>
          <section className="panel activity-panel"><div className="panel-head"><div><h2>Последна активност</h2><p>Последните регистрирани сигнали</p></div><button className="more-btn" aria-label="Повече" onClick={()=>setActiveNav('activity')}>•••</button></div><div className="timeline">{reports.slice(0,4).map(r=><div className="timeline-item" key={r.id}><div className={`timeline-icon ${r.color}`}>{iconFor(r.icon)}</div><div className="timeline-copy"><strong>{r.status}</strong><span>{r.title}</span><small>{r.date}</small></div><button className="timeline-arrow" aria-label="Детайли" onClick={()=>void openReport(r)}><ChevronRight size={15}/></button></div>)}</div><button className="full-link" onClick={()=>setActiveNav('activity')}>Виж всички актуализации <ChevronRight size={15}/></button></section>
        </div>
        <section className="panel reports-panel"><div className="panel-head report-head"><div><h2>Последни сигнали</h2><p>Сигнали, заредени от базата данни</p></div><button className="quiet-btn" onClick={()=>setActiveNav('reports')}>Всички сигнали <ChevronRight size={15}/></button></div>
          <div className="toolbar"><div className="searchbox"><Search size={17}/><input value={query} onChange={e=>setQuery(e.target.value)} placeholder="Търси по сигнал, адрес или номер..."/></div><button className={`filter-btn ${showFilters?'filter-on':''}`} onClick={()=>setShowFilters(!showFilters)}><SlidersHorizontal size={16}/> Филтри <ChevronDown size={14}/></button><span className="result-count">Показани <strong>{filtered.length}</strong> сигнала</span></div>
          {showFilters&&<div className="filter-row"><label>Статус <select value={statusFilter} onChange={e=>setStatusFilter(e.target.value)}><option>Всички статуси</option>{(['Нов сигнал','В проверка','Възложен','В процес','Решен','Отхвърлен'] as Status[]).map(s=><option key={s}>{s}</option>)}</select></label><button className="clear-filter" onClick={()=>{setStatusFilter('Всички статуси');setQuery('');}}>Изчисти филтрите</button></div>}
          <div className="table-scroll"><table><thead><tr><th>СИГНАЛ</th><th>КАТЕГОРИЯ</th><th>ЛОКАЦИЯ</th><th>ДАТА</th><th>СТАТУС</th><th/></tr></thead><tbody>{filtered.map(r=><tr key={r.id} onClick={()=>void openReport(r)}><td><div className={`table-type ${r.color}`}>{iconFor(r.icon)}</div><div className="report-title-cell"><strong>{r.title}</strong><small>{r.id.slice(0,8)}</small></div></td><td><span className="category-cell">{r.category}</span></td><td><span className="location-cell"><MapPin size={14}/>{r.address}</span></td><td className="date-cell">{r.date}</td><td><span className={`status-badge ${statusClass[r.status]}`}><i/>{r.status}</span></td><td><button className="row-action" aria-label="Детайли" onClick={e=>{e.stopPropagation();void openReport(r);}}><ChevronRight size={16}/></button></td></tr>)}</tbody></table>{(filtered.length===0||loading)&&<div className="empty-state">{loading?'Зареждане на сигналите...':'Няма сигнали, отговарящи на търсенето.'}</div>}</div><div className="table-foot"><span>Данните се зареждат от UrbanSignals API / SQL Server.</span><button onClick={()=>void loadData()}>Обнови <ArrowUpRight size={14}/></button></div>
        </section>
        <footer className="footer"><span>© 2026 UrbanSignals · Дипломен проект</span><span><i/> API · свързан с база данни</span><button onClick={()=>notify('Версия на прототипа: 0.2.0')}>Версия 0.2.0</button></footer>
      </div>
    </main>
    {selected&&<div className="modal-backdrop" onClick={()=>setSelected(null)}><section className="detail-modal" onClick={e=>e.stopPropagation()}><button className="modal-close" onClick={()=>setSelected(null)} aria-label="Затвори"><X size={18}/></button><div className={`detail-icon ${selected.color}`}>{iconFor(selected.icon)}</div><div className="detail-id">{selected.id.slice(0,8)} · {selected.date}</div><h2>{selected.title}</h2><div className="detail-meta"><span className={`status-badge ${statusClass[selected.status]}`}><i/>{selected.status}</span><span>{selected.category}</span></div><p className="detail-description">{selected.description}</p><div className="detail-location"><MapPin size={17}/><div><strong>Местоположение</strong><span>{selected.address}</span></div></div><div className="detail-note"><Clock3 size={16}/><span>Статусът и основните данни са заредени от backend. Историята на промените ще бъде добавена в следващ етап.</span></div><section className="comments-section">
  <h3>Коментари ({comments.length})</h3>

  {commentsLoading ? (
    <p>Зареждане на коментарите...</p>
  ) : comments.length === 0 ? (
    <p>Все още няма коментари.</p>
  ) : (
    <div className="comments-list">
      {comments.map(comment => (
        <article className="comment-item" key={comment.id}>
          <p>{comment.body}</p>
          <small>
            {new Date(comment.createdAtUtc).toLocaleString('bg-BG')}
          </small>
        </article>
      ))}
    </div>
  )}

  {currentUser ? (
    <form className="comment-form" onSubmit={submitComment}>
      <textarea
        value={commentText}
        onChange={event => setCommentText(event.target.value)}
        placeholder="Напиши коментар..."
        maxLength={1500}
        required
      />

      <button
        className="primary-btn wide-btn"
        type="submit"
        disabled={commentSubmitting || !commentText.trim()}
      >
        {commentSubmitting ? 'Публикуване...' : 'Публикувай коментар'}
      </button>
    </form>
  ) : (
    <p>Влез в профила си, за да публикуваш коментар.</p>
  )}
</section><button className="primary-btn wide-btn" onClick={()=>setSelected(null)}>Затвори</button></section></div>}
    {showAuth && (
  <div
    className="modal-backdrop"
    onClick={() => setShowAuth(false)}
  >
    <section
      className="new-modal"
      onClick={e => e.stopPropagation()}
    >
      <div className="modal-heading">
        <div>
          <span className="eyebrow">
            URBANSIGNALS · ГРАЖДАНСКИ ПРОФИЛ
          </span>

          <h2>
            {authMode === 'login'
              ? 'Вход в профила'
              : 'Създай профил'}
          </h2>

          <p>
            {authMode === 'login'
              ? 'Влез, за да подаваш и проследяваш сигнали.'
              : 'Регистрирай се като гражданин в UrbanSignals.'}
          </p>
        </div>

        <button
          className="modal-close inline-close"
          type="button"
          onClick={() => setShowAuth(false)}
          aria-label="Затвори"
        >
          <X size={18}/>
        </button>
      </div>

      <div className="form-footer" style={{ justifyContent: 'flex-start', marginBottom: 16 }}>
        <button
          type="button"
          className={authMode === 'login' ? 'primary-btn' : 'secondary-btn'}
          onClick={() => {
            setAuthMode('login');
            setAuthError('');
          }}
        >
          Вход
        </button>

        <button
          type="button"
          className={authMode === 'register' ? 'primary-btn' : 'secondary-btn'}
          onClick={() => {
            setAuthMode('register');
            setAuthError('');
          }}
        >
          Регистрация
        </button>
      </div>

      <form onSubmit={handleAuthSubmit}>
        {authMode === 'register' && (
          <label>
            Име и фамилия
            <input
              value={authFullName}
              onChange={e => setAuthFullName(e.target.value)}
              required
              maxLength={100}
              placeholder="Напр. Иван Иванов"
            />
          </label>
        )}

        <label>
          Имейл адрес
          <input
            type="email"
            value={authEmail}
            onChange={e => setAuthEmail(e.target.value)}
            required
            placeholder="example@email.com"
          />
        </label>

        <label>
          Парола
          <input
            type="password"
            value={authPassword}
            onChange={e => setAuthPassword(e.target.value)}
            required
            minLength={6}
            placeholder="Въведи паролата си"
          />
        </label>

        {authError && (
          <div
            role="alert"
            style={{
              color: '#c84b4b',
              background: '#fff0f0',
              padding: '10px 12px',
              borderRadius: 8,
              fontSize: 11
            }}
          >
            {authError}
          </div>
        )}

        <div className="form-footer">
          <button
            type="button"
            className="secondary-btn"
            onClick={() => setShowAuth(false)}
          >
            Отказ
          </button>

          <button
            className="primary-btn"
            type="submit"
            disabled={authSubmitting}
          >
            {authSubmitting
              ? 'Моля, изчакай...'
              : authMode === 'login'
                ? 'Влез в профила'
                : 'Създай профил'}
          </button>
        </div>
      </form>
    </section>
  </div>
)}
    {showNew&&<div className="modal-backdrop" onClick={()=>setShowNew(false)}><section className="new-modal" onClick={e=>e.stopPropagation()}><div className="modal-heading"><div><span className="eyebrow">НОВ СИГНАЛ</span><h2>Съобщи за проблем</h2><p>Сигналът ще бъде записан в базата данни.</p></div><button className="modal-close inline-close" onClick={()=>setShowNew(false)} aria-label="Затвори"><X size={18}/></button></div><form onSubmit={submitReport}><label>Заглавие <input value={formTitle} onChange={e=>setFormTitle(e.target.value)} minLength={6} maxLength={120} required placeholder="Напр. Повреден тротоар пред блок 12"/></label><label>Категория <select value={formCategory} onChange={e=>setFormCategory(e.target.value)} required>{categories.map(c=><option key={c.id} value={c.id}>{c.name}</option>)}</select></label><label>Адрес или ориентир <input value={formAddress} onChange={e=>setFormAddress(e.target.value)} required maxLength={200} placeholder="Улица, номер или близък обект"/></label><label>Описание <textarea value={formDescription} onChange={e=>setFormDescription(e.target.value)} minLength={20} maxLength={3000} rows={4} required placeholder="Опиши какво се е случило и какъв е рискът..."/><small className="field-hint">Минимум 20 знака.</small></label><div className="form-footer"><button type="button" className="secondary-btn" onClick={()=>setShowNew(false)}>Отказ</button><button className="primary-btn" type="submit" disabled={submitting}><Plus size={17}/>{submitting?'Изпращане...':'Подай сигнал'}</button></div></form></section></div>}
    {toast&&<div role="status" className="toast"><CheckCircle2 size={17}/>{toast}</div>}
  </div>;
}

function NavButton({active,onClick,icon,label,count,dot}:{active:boolean;onClick:()=>void;icon:ReactNode;label:string;count?:number;dot?:boolean}) {
  return <button className={`nav-item ${active?'active':''}`} onClick={onClick}>{icon}<span>{label}</span>{count!==undefined&&<b>{count}</b>}{dot&&<i className="nav-dot"/>}</button>;
}
function StatCard({title,value,note,icon,tint,trend}:{title:string;value:string;note:string;icon:ReactNode;tint:string;trend:string}) {
  return <article className="stat-card"><div className="stat-top"><span>{title}</span><span className={`stat-icon ${tint}`}>{icon}</span></div><div className="stat-value">{value}</div><div className="stat-foot"><span>{note}</span><em className={tint==='amber'?'neutral-trend':''}>{trend}</em></div></article>;
}
